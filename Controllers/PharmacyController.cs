using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Pharmacy_chain.Data;

namespace Pharmacy_chain.Controllers;

public class PharmacyController : Controller
{
    private readonly AppDbContext _db;

    public PharmacyController(AppDbContext db) => _db = db;

    public async Task<IActionResult> Index()
    {
        var pharmacies = await _db.Pharmacies
            .Where(p => p.IsActive)
            .OrderBy(p => p.Name)
            .ToListAsync();
        return View(pharmacies);
    }

    public async Task<IActionResult> Details(int id)
    {
        var pharmacy = await _db.Pharmacies
            .Include(p => p.Inventories.Where(i => i.Quantity > 0))
                .ThenInclude(i => i.Product)
                    .ThenInclude(p => p.Category)
            .FirstOrDefaultAsync(p => p.Id == id && p.IsActive);

        if (pharmacy is null) return NotFound();
        return View(pharmacy);
    }
}
