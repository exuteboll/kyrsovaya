using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Pharmacy_chain.Data;
using Pharmacy_chain.Models;
using Pharmacy_chain.Models.Enums;
using Pharmacy_chain.ViewModels;
using System.Security.Claims;
using System.Text.Json;

namespace Pharmacy_chain.Controllers;

[Authorize]
[AutoValidateAntiforgeryToken]
public class OrderController : Controller
{
    private readonly AppDbContext _db;
    private const string CartKey = "Cart";

    public OrderController(AppDbContext db) => _db = db;

    private List<CartItemViewModel> GetCart() =>
        JsonSerializer.Deserialize<List<CartItemViewModel>>(
            HttpContext.Session.GetString(CartKey) ?? "[]") ?? [];

    private void SetCart(List<CartItemViewModel> cart) =>
        HttpContext.Session.SetString(CartKey, JsonSerializer.Serialize(cart));

    // GET /order/cart
    public IActionResult Cart() => View(GetCart());

    // POST /order/cart/add
    [HttpPost]
    public async Task<IActionResult> AddToCart(int productId, int quantity = 1)
    {
        if (quantity < 1) quantity = 1;

        var product = await _db.Products.FindAsync(productId);
        if (product is null) return NotFound();

        var cart = GetCart();
        var existing = cart.FirstOrDefault(i => i.ProductId == productId);
        if (existing is not null)
            existing.Quantity += quantity;
        else
            cart.Add(new CartItemViewModel
            {
                ProductId   = product.Id,
                ProductName = product.Name,
                UnitPrice   = product.Price,
                Quantity    = quantity
            });

        SetCart(cart);
        TempData["Success"] = $"«{product.Name}» добавлен в корзину.";
        return RedirectToAction("Cart");
    }

    // POST /order/cart/remove/{productId}
    [HttpPost]
    public IActionResult RemoveFromCart(int productId)
    {
        var cart = GetCart();
        cart.RemoveAll(i => i.ProductId == productId);
        SetCart(cart);
        return RedirectToAction("Cart");
    }

    // POST /order/cart/update
    [HttpPost]
    public IActionResult UpdateCart(int productId, int quantity)
    {
        var cart = GetCart();
        var item = cart.FirstOrDefault(i => i.ProductId == productId);
        if (item is not null)
        {
            if (quantity < 1)
                cart.Remove(item);
            else
                item.Quantity = quantity;
        }
        SetCart(cart);
        return RedirectToAction("Cart");
    }

    // GET /order/checkout
    public async Task<IActionResult> Checkout()
    {
        var cart = GetCart();
        if (!cart.Any())
            return RedirectToAction("Cart");

        var vm = new CheckoutViewModel
        {
            Items      = cart,
            Pharmacies = await BuildPharmaciesList()
        };
        return View(vm);
    }

    // POST /order/checkout
    [HttpPost]
    public async Task<IActionResult> Checkout([Bind(Prefix = "")] CheckoutViewModel model)
    {
        var cart = GetCart();
        if (!cart.Any())
            return RedirectToAction("Cart");

        model.Items = cart;

        if (!ModelState.IsValid)
        {
            model.Pharmacies = await BuildPharmaciesList();
            return View(model);
        }

        foreach (var item in cart)
        {
            var inv = await _db.Inventories
                .FirstOrDefaultAsync(i => i.PharmacyId == model.PharmacyId && i.ProductId == item.ProductId);

            if (inv is null || inv.Quantity < item.Quantity)
            {
                ModelState.AddModelError("", $"Недостаточно товара «{item.ProductName}» в выбранной аптеке.");
                model.Pharmacies = await BuildPharmaciesList();
                return View(model);
            }
        }

        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;

        var order = new Order
        {
            UserId      = userId,
            PharmacyId  = model.PharmacyId,
            Comment     = model.Comment,
            TotalAmount = model.Total,
            Status      = OrderStatus.Pending
        };
        _db.Orders.Add(order);
        await _db.SaveChangesAsync();

        foreach (var item in cart)
        {
            _db.OrderItems.Add(new OrderItem
            {
                OrderId   = order.Id,
                ProductId = item.ProductId,
                Quantity  = item.Quantity,
                UnitPrice = item.UnitPrice
            });

            var inv = await _db.Inventories
                .FirstAsync(i => i.PharmacyId == model.PharmacyId && i.ProductId == item.ProductId);
            inv.Quantity -= item.Quantity;
        }
        await _db.SaveChangesAsync();

        SetCart([]);
        TempData["Success"] = $"Заказ №{order.Id} оформлен! Ожидайте подтверждения фармацевтом.";
        return RedirectToAction("Details", new { id = order.Id });
    }

    // GET /order/myorders
    public async Task<IActionResult> MyOrders()
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
        var orders = await _db.Orders
            .Include(o => o.Pharmacy)
            .Include(o => o.Items)
            .Where(o => o.UserId == userId)
            .OrderByDescending(o => o.CreatedAt)
            .ToListAsync();
        return View(orders);
    }

    // GET /order/details/{id}
    public async Task<IActionResult> Details(int id)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
        var order = await _db.Orders
            .Include(o => o.Pharmacy)
            .Include(o => o.Items)
                .ThenInclude(i => i.Product)
            .FirstOrDefaultAsync(o => o.Id == id && o.UserId == userId);

        if (order is null) return NotFound();
        return View(order);
    }

    // POST /order/cancel/{id}
    [HttpPost]
    public async Task<IActionResult> Cancel(int id)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
        var order = await _db.Orders
            .Include(o => o.Items)
            .FirstOrDefaultAsync(o => o.Id == id && o.UserId == userId);

        if (order is null) return NotFound();

        if (order.Status != OrderStatus.Pending)
        {
            TempData["Error"] = "Отменить можно только заказ в статусе «Ожидает подтверждения».";
            return RedirectToAction("Details", new { id });
        }

        foreach (var item in order.Items)
        {
            var inv = await _db.Inventories
                .FirstOrDefaultAsync(i => i.PharmacyId == order.PharmacyId && i.ProductId == item.ProductId);
            if (inv is not null)
                inv.Quantity += item.Quantity;
        }

        order.Status = OrderStatus.Cancelled;
        await _db.SaveChangesAsync();

        TempData["Success"] = "Заказ отменён. Товары возвращены на склад.";
        return RedirectToAction("MyOrders");
    }

    private async Task<List<SelectListItem>> BuildPharmaciesList() =>
        await _db.Pharmacies
            .Where(p => p.IsActive)
            .OrderBy(p => p.Name)
            .Select(p => new SelectListItem { Value = p.Id.ToString(), Text = $"{p.Name} — {p.Address}" })
            .ToListAsync();
}
