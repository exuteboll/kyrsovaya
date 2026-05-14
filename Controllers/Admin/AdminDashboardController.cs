using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Pharmacy_chain.Data;
using Pharmacy_chain.Models.Enums;

namespace Pharmacy_chain.Controllers.Admin;

[Authorize(Roles = "Admin,Pharmacist")]
[AutoValidateAntiforgeryToken]
[Route("admin")]
public class AdminDashboardController : Controller
{
    private readonly AppDbContext _db;

    public AdminDashboardController(AppDbContext db) => _db = db;

    [HttpGet("")]
    public async Task<IActionResult> Index()
    {
        ViewBag.TotalOrders   = await _db.Orders.CountAsync();
        ViewBag.PendingOrders = await _db.Orders.CountAsync(o => o.Status == OrderStatus.Pending);
        ViewBag.TotalProducts = await _db.Products.CountAsync(p => p.IsAvailable);
        ViewBag.TotalUsers    = await _db.Users.CountAsync();

        var recentOrders = await _db.Orders
            .Include(o => o.User)
            .Include(o => o.Pharmacy)
            .OrderByDescending(o => o.CreatedAt)
            .Take(10)
            .ToListAsync();

        return View(recentOrders);
    }
}
