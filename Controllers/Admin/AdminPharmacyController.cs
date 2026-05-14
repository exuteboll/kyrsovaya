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
[Route("admin/pharmacies")]
public class AdminPharmacyController : Controller
{
    private readonly AppDbContext _db;

    public AdminPharmacyController(AppDbContext db) => _db = db;

    [HttpGet("")]
    public async Task<IActionResult> Index(int page = 1)
    {
        const int pageSize = 15;
        var total = await _db.Pharmacies.CountAsync();
        var items = await _db.Pharmacies
            .OrderBy(p => p.Name)
            .Skip((page - 1) * pageSize).Take(pageSize)
            .ToListAsync();
        return View(new PaginatedList<Pharmacy>(items, total, page, pageSize));
    }

    [HttpGet("create")]
    public IActionResult Create() => View(new PharmacyFormViewModel());

    [HttpPost("create")]
    public async Task<IActionResult> Create([Bind(Prefix = "")] PharmacyFormViewModel vm)
    {
        if (!ModelState.IsValid) return View(vm);

        _db.Pharmacies.Add(new Pharmacy
        {
            Name         = vm.Name,
            Address      = vm.Address,
            Phone        = vm.Phone,
            WorkingHours = vm.WorkingHours,
            Latitude     = vm.Latitude,
            Longitude    = vm.Longitude,
            IsActive     = vm.IsActive
        });
        await _db.SaveChangesAsync();
        TempData["Success"] = "Аптека добавлена.";
        return RedirectToAction("Index");
    }

    [HttpGet("edit/{id}")]
    public async Task<IActionResult> Edit(int id)
    {
        var p = await _db.Pharmacies.FindAsync(id);
        if (p is null) return NotFound();

        return View(new PharmacyFormViewModel
        {
            Id           = p.Id,
            Name         = p.Name,
            Address      = p.Address,
            Phone        = p.Phone,
            WorkingHours = p.WorkingHours,
            Latitude     = p.Latitude,
            Longitude    = p.Longitude,
            IsActive     = p.IsActive
        });
    }

    [HttpPost("edit/{id}")]
    public async Task<IActionResult> Edit(int id, [Bind(Prefix = "")] PharmacyFormViewModel vm)
    {
        if (!ModelState.IsValid) return View(vm);

        var p = await _db.Pharmacies.FindAsync(id);
        if (p is null) return NotFound();

        p.Name         = vm.Name;
        p.Address      = vm.Address;
        p.Phone        = vm.Phone;
        p.WorkingHours = vm.WorkingHours;
        p.Latitude     = vm.Latitude;
        p.Longitude    = vm.Longitude;
        p.IsActive     = vm.IsActive;

        await _db.SaveChangesAsync();
        TempData["Success"] = "Аптека обновлена.";
        return RedirectToAction("Index");
    }

    [HttpPost("delete/{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var p = await _db.Pharmacies.FindAsync(id);
        if (p is null) return NotFound();

        p.IsActive = false;
        await _db.SaveChangesAsync();
        TempData["Success"] = "Аптека деактивирована.";
        return RedirectToAction("Index");
    }
}
