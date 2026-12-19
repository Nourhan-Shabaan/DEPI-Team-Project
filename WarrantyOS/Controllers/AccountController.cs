using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using UserAdministration.BusinessLogic.DTOs;
using UserAdministration.BusinessLogic.Services;
using UserAdministration.DataAccess.Models;
using UserAdministration.WarrantyOS.ViewModels;

namespace UserAdministration.WarrantyOS.Controllers;

public sealed class AccountController(UserManager<ApplicationUser> users, SignInManager<ApplicationUser> signIn, IUserAdministrationService administration) : Controller
{
    [AllowAnonymous]
    public IActionResult Login(string? returnUrl = null)
    {
        if (User.Identity?.IsAuthenticated == true)
            return User.IsInRole("Admin")
                ? RedirectToAction("Index", "Admin")
                : RedirectToAction("Index", "Profile");

        ViewData["ReturnUrl"] = returnUrl;
        return View();
    }

    [HttpPost, AllowAnonymous, ValidateAntiForgeryToken]
    public async Task<IActionResult> Login(LoginViewModel model, string? returnUrl = null)
    {
        ViewData["ReturnUrl"] = returnUrl;
        if (!ModelState.IsValid) return View(model);
        var user = await users.FindByEmailAsync(model.Email);
        var attempt = user is { IsActive: true }
            ? await signIn.PasswordSignInAsync(user.UserName!, model.Password, model.RememberMe, lockoutOnFailure: true)
            : null;
        if (attempt?.Succeeded != true)
        { ModelState.AddModelError(string.Empty, "Email or password is incorrect, or this account is inactive."); return View(model); }
        var defaultUrl = await users.IsInRoleAsync(user!, "Admin")
            ? Url.Action("Index", "Admin")!
            : Url.Action("Index", "Profile")!;
        return LocalRedirect(Url.IsLocalUrl(returnUrl) ? returnUrl! : defaultUrl);
    }

    [AllowAnonymous]
    public IActionResult Register()
    {
        if (User.Identity?.IsAuthenticated == true)
            return User.IsInRole("Admin")
                ? RedirectToAction("Index", "Admin")
                : RedirectToAction("Index", "Profile");

        return View();
    }

    [HttpPost, AllowAnonymous, ValidateAntiForgeryToken]
    public async Task<IActionResult> Register(RegisterViewModel model)
    {
        if (!ModelState.IsValid) return View(model);
        var result = await administration.RegisterAsync(new RegisterDto(model.FullName, model.Email, model.Password));
        if (!result.Succeeded) { foreach (var error in result.Errors) ModelState.AddModelError(string.Empty, error); return View(model); }
        TempData["Success"] = "Account created. You can sign in now.";
        return RedirectToAction(nameof(Login));
    }

    [Authorize, HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Logout() { await signIn.SignOutAsync(); return RedirectToAction(nameof(Login)); }

    [AllowAnonymous]
    public IActionResult AccessDenied() => View();

    [AllowAnonymous]
    public IActionResult Error() => View();
}