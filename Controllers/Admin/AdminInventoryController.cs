using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Pharmacy_chain.Data;
using Pharmacy_chain.ViewModels;
using Pharmacy_chain.ViewModels.Admin;

namespace Pharmacy_chain.Controllers.Admin;

[Authorize(Roles = "Admin,Pharmacist")]
[AutoValidateAntiforgeryToken]
[Route("admin/inventory")]
public class AdminInventoryController : Controller
{
    private readonly AppDbContext _db;

    public AdminInventoryController(AppDbContext db) => _db = db;

    [HttpGet("")]
    public async Task<IActionResult> Index(int? pharmacyId)
    {
        var query = _db.Inventories
            .Include(i => i.Pharmacy)
            .Include(i => i.Product)
            .AsQueryable();

        if (pharmacyId.HasValue)
            query = query.Where(i => i.PharmacyId == pharmacyId);

        ViewBag.Pharmacies = await _db.Pharmacies
            .Where(p => p.IsActive)
            .OrderBy(p => p.Name)
            .Select(p => new SelectListItem { Value = p.Id.ToString(), Text = p.Name })
            .ToListAsync();
        ViewBag.PharmacyId = pharmacyId;

        const int pageSize = 20;
        int page = 1;
        if (HttpContext.Request.Query.TryGetValue("page", out var pageStr))
            int.TryParse(pageStr, out page);
        if (page < 1) page = 1;

        var total = await query.CountAsync();
        var items = await query
            .OrderBy(i => i.Pharmacy.Name)
            .ThenBy(i => i.Product.Name)
            .Skip((page - 1) * pageSize).Take(pageSize)
            .ToListAsync();

        return View(new PaginatedList<Pharmacy_chain.Models.Inventory>(items, total, page, pageSize));
    }

    [HttpGet("edit/{id}")]
    public async Task<IActionResult> Edit(int id)
    {
        var inv = await _db.Inventories
            .Include(i => i.Pharmacy)
            .Include(i => i.Product)
            .FirstOrDefaultAsync(i => i.Id == id);

        if (inv is null) return NotFound();

        return View(new InventoryEditViewModel
        {
            Id           = inv.Id,
            PharmacyName = inv.Pharmacy.Name,
            ProductName  = inv.Product.Name,
            Quantity     = inv.Quantity
        });
    }

    [HttpPost("edit/{id}")]
    public async Task<IActionResult> Edit(int id, [Bind(Prefix = "")] InventoryEditViewModel vm)
    {
        if (!ModelState.IsValid) return View(vm);

        var inv = await _db.Inventories.FindAsync(id);
        if (inv is null) return NotFound();

        inv.Quantity = vm.Quantity;
        await _db.SaveChangesAsync();
        TempData["Success"] = "Количество обновлено.";
        return RedirectToAction("Index");
    }
}
