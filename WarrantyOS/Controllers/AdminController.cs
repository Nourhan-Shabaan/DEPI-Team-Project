using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using UserAdministration.BusinessLogic.DTOs;
using UserAdministration.BusinessLogic.Services;
using UserAdministration.DataAccess.Models;
using UserAdministration.WarrantyOS.ViewModels;

namespace UserAdministration.WarrantyOS.Controllers;

[Authorize(Roles = "Admin")]
public sealed class AdminController(IUserAdministrationService service, RoleManager<ApplicationRole> roles, UserManager<ApplicationUser> users) : Controller
{
    public async Task<IActionResult> Index()
    {
        var allUsers = await service.GetUsersAsync();
        var allRoles = await service.GetRolesAsync();
        var today = DateTime.UtcNow.Date;
        var days = Enumerable.Range(0, 14).Select(offset => today.AddDays(offset - 13)).ToArray();
        var counts = days.Select(day => allUsers.Count(user => user.CreatedOnUtc.Date == day)).ToArray();
        var maximum = Math.Max(counts.DefaultIfEmpty().Max(), 1);
        var activity = days.Select((day, index) => new DashboardActivityDay(day.ToString("ddd"), counts[index], Math.Max(7, counts[index] * 100 / maximum))).ToArray();
        var model = new AdminDashboardViewModel
        {
            TotalUsers = allUsers.Count,
            ActiveUsers = allUsers.Count(user => user.IsActive),
            DisabledUsers = allUsers.Count(user => !user.IsActive),
            TotalRoles = allRoles.Count,
            AdminUsers = allUsers.Count(user => user.Roles.Contains("Admin")),
            Roles = allRoles,
            RecentUsers = allUsers.OrderByDescending(user => user.CreatedOnUtc).Take(6).ToArray(),
            RegistrationActivity = activity
        };
        return View(model);
    }

    public async Task<IActionResult> Users() => View(await service.GetUsersAsync());

    public async Task<IActionResult> CreateUser() => View(await PrepareAsync(new AdminUserViewModel()));

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> CreateUser(AdminUserViewModel model)
    {
        if (string.IsNullOrWhiteSpace(model.Password)) ModelState.AddModelError(nameof(model.Password), "A password is required for a new user.");
        if (!ModelState.IsValid) return View(await PrepareAsync(model));
        var result = await service.RegisterAsync(new RegisterDto(model.FullName, model.Email, model.Password!));
        if (!result.Succeeded) { foreach (var error in result.Errors) ModelState.AddModelError(string.Empty, error); return View(await PrepareAsync(model)); }
        var user = await users.FindByEmailAsync(model.Email);
        if (user is not null && model.SelectedRoles.Count > 0)
        {
            if (await users.IsInRoleAsync(user, "Customer")) await users.RemoveFromRoleAsync(user, "Customer");
            var assigned = await users.AddToRolesAsync(user, model.SelectedRoles);
            if (!assigned.Succeeded) { TempData["Error"] = string.Join(" ", assigned.Errors.Select(error => error.Description)); return RedirectToAction(nameof(Index)); }
        }
        TempData["Success"] = "User created.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> EditUser(int id)
    {
        var user = await service.GetUserAsync(id);
        if (user is null) return NotFound();
        return View(await PrepareAsync(new AdminUserViewModel { Id = user.Id, FullName = user.FullName, Email = user.Email, IsActive = user.IsActive, SelectedRoles = user.Roles.ToList() }));
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> EditUser(AdminUserViewModel model)
    {
        ModelState.Remove(nameof(model.Password));
        if (model.Id is null) ModelState.AddModelError(nameof(model.Id), "User ID is required.");
        if (int.TryParse(users.GetUserId(User), out var currentId) && model.Id == currentId && (!model.IsActive || !model.SelectedRoles.Contains("Admin")))
        { ModelState.AddModelError(string.Empty, "You cannot deactivate yourself or remove your own Admin role."); return View(await PrepareAsync(model)); }
        if (!ModelState.IsValid) return View(await PrepareAsync(model));
        var result = await service.UpdateUserAsync(new UpdateUserDto(model.Id!.Value, model.FullName, model.Email, model.IsActive, model.SelectedRoles));
        if (result.Succeeded)
        {
            var activeResult = await service.SetActiveAsync(model.Id.Value, model.IsActive);
            if (!activeResult.Succeeded) result = activeResult;
        }
        if (!result.Succeeded) { foreach (var error in result.Errors) ModelState.AddModelError(string.Empty, error); return View(await PrepareAsync(model)); }
        TempData["Success"] = "User updated.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> ToggleActive(int id)
    {
        if (int.TryParse(users.GetUserId(User), out var currentId) && id == currentId)
        { TempData["Error"] = "You cannot deactivate your own account."; return RedirectToAction(nameof(Index)); }
        var user = await service.GetUserAsync(id);
        if (user is null) return NotFound();
        var result = await service.SetActiveAsync(id, !user.IsActive);
        TempData[result.Succeeded ? "Success" : "Error"] = result.Succeeded ? "Account status changed." : string.Join(" ", result.Errors);
        return RedirectToAction(nameof(Index));
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteUser(int id)
    {
        if (int.TryParse(users.GetUserId(User), out var currentId) && id == currentId)
        { TempData["Error"] = "You cannot delete your own account."; return RedirectToAction(nameof(Index)); }
        var result = await service.DeleteUserAsync(id);
        TempData[result.Succeeded ? "Success" : "Error"] = result.Succeeded ? "User deleted." : string.Join(" ", result.Errors);
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Roles() => View(await service.GetRolesAsync());

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> CreateRole(CreateRoleViewModel model)
    {
        if (!ModelState.IsValid) return View("Roles", await service.GetRolesAsync());
        var result = await service.CreateRoleAsync(new CreateRoleDto(model.Name, model.Description));
        TempData[result.Succeeded ? "Success" : "Error"] = result.Succeeded ? "Role created." : string.Join(" ", result.Errors);
        return RedirectToAction(nameof(Roles));
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteRole(int id)
    {
        var result = await service.DeleteRoleAsync(id);
        TempData[result.Succeeded ? "Success" : "Error"] = result.Succeeded ? "Role deleted." : string.Join(" ", result.Errors);
        return RedirectToAction(nameof(Roles));
    }

    private async Task<AdminUserViewModel> PrepareAsync(AdminUserViewModel model)
    { model.AvailableRoles = await roles.Roles.OrderBy(role => role.Name).Select(role => role.Name!).ToListAsync(); return model; }
}


