using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Pharmacy_chain.Data;
using Pharmacy_chain.Models;
using Pharmacy_chain.Models.Enums;
using Pharmacy_chain.ViewModels;

namespace Pharmacy_chain.Controllers.Admin;

[Authorize(Roles = "Admin,Pharmacist")]
[AutoValidateAntiforgeryToken]
[Route("admin/orders")]
public class AdminOrderController : Controller
{
    private readonly AppDbContext _db;

    public AdminOrderController(AppDbContext db) => _db = db;

    [HttpGet("")]
    public async Task<IActionResult> Index(OrderStatus? status, int page = 1)
    {
        const int pageSize = 20;
        var query = _db.Orders
            .Include(o => o.User)
            .Include(o => o.Pharmacy)
            .AsQueryable();

        if (status.HasValue)
            query = query.Where(o => o.Status == status);

        ViewBag.CurrentStatus = status;
        var total = await query.CountAsync();
        var items = await query
            .OrderByDescending(o => o.CreatedAt)
            .Skip((page - 1) * pageSize).Take(pageSize)
            .ToListAsync();
        return View(new PaginatedList<Order>(items, total, page, pageSize));
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> Details(int id)
    {
        var order = await _db.Orders
            .Include(o => o.User)
            .Include(o => o.Pharmacy)
            .Include(o => o.Items)
                .ThenInclude(i => i.Product)
            .FirstOrDefaultAsync(o => o.Id == id);

        if (order is null) return NotFound();
        return View(order);
    }

    [HttpPost("confirm/{id}")]
    public async Task<IActionResult> Confirm(int id)
    {
        var order = await _db.Orders.FindAsync(id);
        if (order is null) return NotFound();

        if (order.Status != OrderStatus.Pending)
        {
            TempData["Error"] = "Подтвердить можно только заказ в статусе «Ожидает».";
            return RedirectToAction("Details", new { id });
        }

        order.Status = OrderStatus.Confirmed;
        await _db.SaveChangesAsync();
        TempData["Success"] = "Заказ подтверждён.";
        return RedirectToAction("Details", new { id });
    }

    [HttpPost("complete/{id}")]
    public async Task<IActionResult> Complete(int id)
    {
        var order = await _db.Orders.FindAsync(id);
        if (order is null) return NotFound();

        if (order.Status != OrderStatus.Confirmed)
        {
            TempData["Error"] = "Выдать можно только подтверждённый заказ.";
            return RedirectToAction("Details", new { id });
        }

        order.Status = OrderStatus.Completed;
        await _db.SaveChangesAsync();
        TempData["Success"] = "Заказ выдан клиенту.";
        return RedirectToAction("Details", new { id });
    }

    [HttpPost("cancel/{id}")]
    public async Task<IActionResult> Cancel(int id)
    {
        var order = await _db.Orders
            .Include(o => o.Items)
            .FirstOrDefaultAsync(o => o.Id == id);

        if (order is null) return NotFound();

        if (order.Status == OrderStatus.Completed)
        {
            TempData["Error"] = "Нельзя отменить уже выданный заказ.";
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
        TempData["Success"] = "Заказ отменён, товары возвращены на склад.";
        return RedirectToAction("Details", new { id });
    }
}
