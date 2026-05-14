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
[Route("admin/categories")]
public class AdminCategoryController : Controller
{
    private readonly AppDbContext _db;

    public AdminCategoryController(AppDbContext db) => _db = db;

    [HttpGet("")]
    public async Task<IActionResult> Index(int page = 1)
    {
        const int pageSize = 15;
        var total = await _db.Categories.CountAsync();
        var items = await _db.Categories
            .Include(c => c.Products)
            .OrderBy(c => c.Name)
            .Skip((page - 1) * pageSize).Take(pageSize)
            .ToListAsync();
        return View(new PaginatedList<Category>(items, total, page, pageSize));
    }

    [HttpGet("create")]
    public IActionResult Create() => View(new CategoryFormViewModel());

    [HttpPost("create")]
    public async Task<IActionResult> Create([Bind(Prefix = "")] CategoryFormViewModel vm)
    {
        if (!ModelState.IsValid) return View(vm);

        _db.Categories.Add(new Category { Name = vm.Name, Description = vm.Description });
        await _db.SaveChangesAsync();
        TempData["Success"] = "Категория добавлена.";
        return RedirectToAction("Index");
    }

    [HttpGet("edit/{id}")]
    public async Task<IActionResult> Edit(int id)
    {
        var c = await _db.Categories.FindAsync(id);
        if (c is null) return NotFound();
        return View(new CategoryFormViewModel { Id = c.Id, Name = c.Name, Description = c.Description });
    }

    [HttpPost("edit/{id}")]
    public async Task<IActionResult> Edit(int id, [Bind(Prefix = "")] CategoryFormViewModel vm)
    {
        if (!ModelState.IsValid) return View(vm);

        var c = await _db.Categories.FindAsync(id);
        if (c is null) return NotFound();

        c.Name        = vm.Name;
        c.Description = vm.Description;
        await _db.SaveChangesAsync();
        TempData["Success"] = "Категория обновлена.";
        return RedirectToAction("Index");
    }

    [HttpPost("delete/{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        if (await _db.Products.AnyAsync(p => p.CategoryId == id))
        {
            TempData["Error"] = "Нельзя удалить категорию, к которой привязаны товары.";
            return RedirectToAction("Index");
        }

        var c = await _db.Categories.FindAsync(id);
        if (c is null) return NotFound();

        _db.Categories.Remove(c);
        await _db.SaveChangesAsync();
        TempData["Success"] = "Категория удалена.";
        return RedirectToAction("Index");
    }
}
