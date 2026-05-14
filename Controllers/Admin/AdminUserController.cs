using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Pharmacy_chain.Models;
using Pharmacy_chain.ViewModels;

namespace Pharmacy_chain.Controllers.Admin;

[Authorize(Roles = "Admin")]
[AutoValidateAntiforgeryToken]
[Route("admin/users")]
public class AdminUserController : Controller
{
    private readonly Microsoft.AspNetCore.Identity.UserManager<ApplicationUser> _userManager;

    public AdminUserController(Microsoft.AspNetCore.Identity.UserManager<ApplicationUser> userManager)
        => _userManager = userManager;

    [HttpGet("")]
    public async Task<IActionResult> Index(int page = 1)
    {
        const int pageSize = 20;
        var total = await _userManager.Users.CountAsync();
        var users = await _userManager.Users
            .OrderBy(u => u.FullName)
            .Skip((page - 1) * pageSize).Take(pageSize)
            .ToListAsync();

        var rolesMap = new Dictionary<string, IList<string>>();
        foreach (var u in users)
            rolesMap[u.Id] = await _userManager.GetRolesAsync(u);

        ViewBag.RolesMap = rolesMap;
        return View(new PaginatedList<ApplicationUser>(users, total, page, pageSize));
    }

    [HttpPost("block/{id}")]
    public async Task<IActionResult> Block(string id)
    {
        var user = await _userManager.FindByIdAsync(id);
        if (user is null) return NotFound();

        user.IsBlocked = true;
        await _userManager.UpdateAsync(user);
        TempData["Success"] = $"Пользователь {user.Email} заблокирован.";
        return RedirectToAction("Index");
    }

    [HttpPost("unblock/{id}")]
    public async Task<IActionResult> Unblock(string id)
    {
        var user = await _userManager.FindByIdAsync(id);
        if (user is null) return NotFound();

        user.IsBlocked = false;
        await _userManager.UpdateAsync(user);
        TempData["Success"] = $"Пользователь {user.Email} разблокирован.";
        return RedirectToAction("Index");
    }
}
