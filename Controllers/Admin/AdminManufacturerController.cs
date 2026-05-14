using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Pharmacy_chain.Data;
using Pharmacy_chain.Models;
using Pharmacy_chain.ViewModels;
using Pharmacy_chain.ViewModels.Admin;

namespace Pharmacy_chain.Controllers.Admin;

[Authorize(Roles = "Admin,Pharmacist")]
[AutoValidateAntiforgeryToken]
[Route("admin/manufacturers")]
public class AdminManufacturerController : Controller
{
    private readonly AppDbContext _db;

    public AdminManufacturerController(AppDbContext db) => _db = db;

    [HttpGet("")]
    public async Task<IActionResult> Index(int page = 1)
    {
        const int pageSize = 15;
        var total = await _db.Manufacturers.CountAsync();
        var items = await _db.Manufacturers
            .Include(m => m.Products)
            .OrderBy(m => m.Name)
            .Skip((page - 1) * pageSize).Take(pageSize)
            .ToListAsync();
        return View(new PaginatedList<Manufacturer>(items, total, page, pageSize));
    }

    [HttpGet("create")]
    public IActionResult Create() => View(new ManufacturerFormViewModel());

    [HttpPost("create")]
    public async Task<IActionResult> Create([Bind(Prefix = "")] ManufacturerFormViewModel vm)
    {
        if (!ModelState.IsValid) return View(vm);

        _db.Manufacturers.Add(new Manufacturer { Name = vm.Name, Country = vm.Country });
        await _db.SaveChangesAsync();
        TempData["Success"] = "Производитель добавлен.";
        return RedirectToAction("Index");
    }

    [HttpGet("edit/{id}")]
    public async Task<IActionResult> Edit(int id)
    {
        var m = await _db.Manufacturers.FindAsync(id);
        if (m is null) return NotFound();
        return View(new ManufacturerFormViewModel { Id = m.Id, Name = m.Name, Country = m.Country });
    }

    [HttpPost("edit/{id}")]
    public async Task<IActionResult> Edit(int id, [Bind(Prefix = "")] ManufacturerFormViewModel vm)
    {
        if (!ModelState.IsValid) return View(vm);

        var m = await _db.Manufacturers.FindAsync(id);
        if (m is null) return NotFound();

        m.Name    = vm.Name;
        m.Country = vm.Country;
        await _db.SaveChangesAsync();
        TempData["Success"] = "Производитель обновлён.";
        return RedirectToAction("Index");
    }

    [HttpPost("delete/{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        if (await _db.Products.AnyAsync(p => p.ManufacturerId == id))
        {
            TempData["Error"] = "Нельзя удалить производителя, к которому привязаны товары.";
            return RedirectToAction("Index");
        }

        var m = await _db.Manufacturers.FindAsync(id);
        if (m is null) return NotFound();

        _db.Manufacturers.Remove(m);
        await _db.SaveChangesAsync();
        TempData["Success"] = "Производитель удалён.";
        return RedirectToAction("Index");
    }
}
