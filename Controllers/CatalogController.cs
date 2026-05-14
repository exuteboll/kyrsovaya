using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Pharmacy_chain.Data;
using Pharmacy_chain.Models;
using Pharmacy_chain.ViewModels;

namespace Pharmacy_chain.Controllers;

public class CatalogController : Controller
{
    private readonly AppDbContext _db;

    public CatalogController(AppDbContext db) => _db = db;

    public async Task<IActionResult> Index(string? search, int? categoryId, int? manufacturerId, bool? requiresPrescription, int page = 1)
    {
        const int pageSize = 12;

        var query = _db.Products
            .Include(p => p.Category)
            .Include(p => p.Manufacturer)
            .Where(p => p.IsAvailable)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(search))
        {
            var pattern = $"%{search}%";
            query = query.Where(p =>
                EF.Functions.ILike(p.Name, pattern) ||
                (p.ActiveIngredient != null && EF.Functions.ILike(p.ActiveIngredient, pattern)));
        }

        if (categoryId.HasValue)
            query = query.Where(p => p.CategoryId == categoryId);

        if (manufacturerId.HasValue)
            query = query.Where(p => p.ManufacturerId == manufacturerId);

        if (requiresPrescription.HasValue)
            query = query.Where(p => p.RequiresPrescription == requiresPrescription);

        var totalCount = await query.CountAsync();
        var items = await query
            .OrderBy(p => p.Name)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        var vm = new CatalogFilterViewModel
        {
            Search               = search,
            CategoryId           = categoryId,
            ManufacturerId       = manufacturerId,
            RequiresPrescription = requiresPrescription,
            Products             = new PaginatedList<Product>(items, totalCount, page, pageSize),
            Categories           = await _db.Categories
                                       .OrderBy(c => c.Name)
                                       .Select(c => new SelectListItem { Value = c.Id.ToString(), Text = c.Name })
                                       .ToListAsync(),
            Manufacturers        = await _db.Manufacturers
                                       .OrderBy(m => m.Name)
                                       .Select(m => new SelectListItem { Value = m.Id.ToString(), Text = m.Name })
                                       .ToListAsync()
        };

        return View(vm);
    }

    public async Task<IActionResult> Details(int id)
    {
        var product = await _db.Products
            .Include(p => p.Category)
            .Include(p => p.Manufacturer)
            .Include(p => p.Inventories)
                .ThenInclude(i => i.Pharmacy)
            .FirstOrDefaultAsync(p => p.Id == id);

        if (product is null) return NotFound();

        if (!string.IsNullOrWhiteSpace(product.ActiveIngredient))
        {
            var ingredient = product.ActiveIngredient.Trim();
            ViewBag.Analogues = await _db.Products
                .Include(p => p.Manufacturer)
                .Where(p => p.Id != id && p.IsAvailable &&
                            p.ActiveIngredient != null &&
                            EF.Functions.ILike(p.ActiveIngredient, ingredient))
                .OrderBy(p => p.Name)
                .ToListAsync();
        }
        else
        {
            ViewBag.Analogues = new List<Product>();
        }

        return View(product);
    }
}
