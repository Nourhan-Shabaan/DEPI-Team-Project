using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using UserAdministration.DataAccess.Models;

namespace UserAdministration.WarrantyOS.Controllers;

[Authorize]
public sealed class DashboardController(UserManager<ApplicationUser> users) : Controller
{
    public async Task<IActionResult> Index()
    {
        if (User.IsInRole("Admin"))
            return RedirectToAction("Index", "Admin");

        var user = await users.GetUserAsync(User);
        if (user is null)
            return RedirectToAction("Login", "Account");

        return View(user);
    }
}