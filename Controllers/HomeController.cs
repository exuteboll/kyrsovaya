using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Pharmacy_chain.Data;
using Pharmacy_chain.Models;
using System.Diagnostics;

namespace Pharmacy_chain.Controllers;

public class HomeController : Controller
{
    private readonly AppDbContext _db;

    public HomeController(AppDbContext db) => _db = db;

    public async Task<IActionResult> Index()
    {
        ViewBag.PharmacyCount = await _db.Pharmacies.CountAsync(p => p.IsActive);
        ViewBag.ProductCount  = await _db.Products.CountAsync(p => p.IsAvailable);
        ViewBag.CategoryCount = await _db.Categories.CountAsync();

        var featured = await _db.Products
            .Include(p => p.Category)
            .Where(p => p.IsAvailable)
            .OrderBy(p => p.Id)
            .Take(6)
            .ToListAsync();

        return View(featured);
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}

