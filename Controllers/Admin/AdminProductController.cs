using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Pharmacy_chain.Data;
using Pharmacy_chain.Models;
using Pharmacy_chain.ViewModels;
using Pharmacy_chain.ViewModels.Admin;

namespace Pharmacy_chain.Controllers.Admin;

[Authorize(Roles = "Admin,Pharmacist")]
[AutoValidateAntiforgeryToken]
[Route("admin/products")]
public class AdminProductController : Controller
{
    private readonly AppDbContext _db;

    public AdminProductController(AppDbContext db) => _db = db;

    [HttpGet("")]
    public async Task<IActionResult> Index(string? search, int page = 1)
    {
        const int pageSize = 15;
        var query = _db.Products
            .Include(p => p.Category)
            .Include(p => p.Manufacturer)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(search))
        {
            var pattern = $"%{search}%";
            query = query.Where(p => EF.Functions.ILike(p.Name, pattern));
        }

        var total = await query.CountAsync();
        var items = await query.OrderBy(p => p.Name)
            .Skip((page - 1) * pageSize).Take(pageSize).ToListAsync();

        ViewBag.Search = search;
        return View(new PaginatedList<Product>(items, total, page, pageSize));
    }

    [HttpGet("create")]
    public async Task<IActionResult> Create() =>
        View(await FillLists(new ProductFormViewModel()));

    [HttpPost("create")]
    public async Task<IActionResult> Create([Bind(Prefix = "")] ProductFormViewModel vm)
    {
        if (!ModelState.IsValid)
            return View(await FillLists(vm));

        _db.Products.Add(new Product
        {
            Name                 = vm.Name,
            Description          = vm.Description,
            ActiveIngredient     = vm.ActiveIngredient,
            Dosage               = vm.Dosage,
            Price                = vm.Price,
            RequiresPrescription = vm.RequiresPrescription,
            IsAvailable          = vm.IsAvailable,
            ImageUrl             = vm.ImageUrl,
            CategoryId           = vm.CategoryId,
            ManufacturerId       = vm.ManufacturerId
        });
        await _db.SaveChangesAsync();
        TempData["Success"] = "Товар добавлен.";
        return RedirectToAction("Index");
    }

    [HttpGet("edit/{id}")]
    public async Task<IActionResult> Edit(int id)
    {
        var p = await _db.Products.FindAsync(id);
        if (p is null) return NotFound();

        return View(await FillLists(new ProductFormViewModel
        {
            Id                   = p.Id,
            Name                 = p.Name,
            Description          = p.Description,
            ActiveIngredient     = p.ActiveIngredient,
            Dosage               = p.Dosage,
            Price                = p.Price,
            RequiresPrescription = p.RequiresPrescription,
            IsAvailable          = p.IsAvailable,
            ImageUrl             = p.ImageUrl,
            CategoryId           = p.CategoryId,
            ManufacturerId       = p.ManufacturerId
        }));
    }

    [HttpPost("edit/{id}")]
    public async Task<IActionResult> Edit(int id, [Bind(Prefix = "")] ProductFormViewModel vm)
    {
        if (!ModelState.IsValid)
            return View(await FillLists(vm));

        var p = await _db.Products.FindAsync(id);
        if (p is null) return NotFound();

        p.Name                 = vm.Name;
        p.Description          = vm.Description;
        p.ActiveIngredient     = vm.ActiveIngredient;
        p.Dosage               = vm.Dosage;
        p.Price                = vm.Price;
        p.RequiresPrescription = vm.RequiresPrescription;
        p.IsAvailable          = vm.IsAvailable;
        p.ImageUrl             = vm.ImageUrl;
        p.CategoryId           = vm.CategoryId;
        p.ManufacturerId       = vm.ManufacturerId;

        await _db.SaveChangesAsync();
        TempData["Success"] = "Изменения сохранены.";
        return RedirectToAction("Index");
    }

    [HttpPost("delete/{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var p = await _db.Products.FindAsync(id);
        if (p is null) return NotFound();

        p.IsAvailable = false;
        await _db.SaveChangesAsync();
        TempData["Success"] = "Товар скрыт из каталога.";
        return RedirectToAction("Index");
    }

    private async Task<ProductFormViewModel> FillLists(ProductFormViewModel vm)
    {
        vm.Categories = await _db.Categories
            .OrderBy(c => c.Name)
            .Select(c => new SelectListItem { Value = c.Id.ToString(), Text = c.Name })
            .ToListAsync();
        vm.Manufacturers = await _db.Manufacturers
            .OrderBy(m => m.Name)
            .Select(m => new SelectListItem { Value = m.Id.ToString(), Text = m.Name })
            .ToListAsync();
        return vm;
    }
}
