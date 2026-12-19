using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using UserAdministration.BusinessLogic.DTOs;
using DataAccess.Contexts;
using UserAdministration.DataAccess.Models;

namespace UserAdministration.BusinessLogic.Services;

public sealed class UserAdministrationService(
    UserManager<ApplicationUser> users,
    RoleManager<ApplicationRole> roles,
    ApplicationDbContext db) : IUserAdministrationService
{
    public async Task<IReadOnlyList<UserSummaryDto>> GetUsersAsync(CancellationToken ct = default)
    {
        var list = await users.Users.OrderBy(user => user.FullName).ToListAsync(ct);
        var result = new List<UserSummaryDto>(list.Count);
        foreach (var user in list) result.Add(await MapAsync(user));
        return result;
    }

    public async Task<UserSummaryDto?> GetUserAsync(int id, CancellationToken ct = default)
    {
        var user = await users.FindByIdAsync(id.ToString());
        return user is null ? null : await MapAsync(user);
    }

    public async Task<(bool Succeeded, string[] Errors)> RegisterAsync(RegisterDto request, CancellationToken ct = default)
    {
        var user = new ApplicationUser { UserName = request.Email.Trim(), Email = request.Email.Trim(), FullName = request.FullName.Trim(), IsActive = true };
        var created = await users.CreateAsync(user, request.Password);
        if (!created.Succeeded) return Fail(created);
        var role = await roles.RoleExistsAsync("Customer") ? "Customer" : null;
        if (role is not null)
        {
            var assigned = await users.AddToRoleAsync(user, role);
            if (!assigned.Succeeded) { await users.DeleteAsync(user); return Fail(assigned); }
        }
        return (true, []);
    }

    public async Task<(bool Succeeded, string[] Errors)> UpdateUserAsync(UpdateUserDto request, CancellationToken ct = default)
    {
        var user = await users.FindByIdAsync(request.Id.ToString());
        if (user is null) return (false, ["User was not found."]);
        var validRoles = new List<string>();
        foreach (var name in request.Roles.Distinct())
        {
            if (!await roles.RoleExistsAsync(name)) return (false, [$"Role '{name}' was not found."]);
            validRoles.Add(name);
        }
        await using var transaction = await db.Database.BeginTransactionAsync(ct);
        user.FullName = request.FullName.Trim(); user.Email = request.Email.Trim(); user.UserName = request.Email.Trim();
        var updated = await users.UpdateAsync(user);
        if (!updated.Succeeded) return Fail(updated);
        var current = await users.GetRolesAsync(user);
        var remove = await users.RemoveFromRolesAsync(user, current);
        if (!remove.Succeeded) return Fail(remove);
        if (validRoles.Count > 0)
        {
            var add = await users.AddToRolesAsync(user, validRoles);
            if (!add.Succeeded) return Fail(add);
        }
        var securityStamp = await users.UpdateSecurityStampAsync(user);
        if (!securityStamp.Succeeded) return Fail(securityStamp);
        await transaction.CommitAsync(ct);
        return (true, []);
    }

    public async Task<(bool Succeeded, string[] Errors)> SetActiveAsync(int id, bool active, CancellationToken ct = default)
    {
        var user = await users.FindByIdAsync(id.ToString());
        if (user is null) return (false, ["User was not found."]);
        user.IsActive = active;
        var result = await users.UpdateAsync(user);
        if (result.Succeeded && !active) await users.UpdateSecurityStampAsync(user);
        return result.Succeeded ? (true, []) : Fail(result);
    }

    public async Task<(bool Succeeded, string[] Errors)> DeleteUserAsync(int id, CancellationToken ct = default)
    {
        var user = await users.FindByIdAsync(id.ToString());
        if (user is null) return (false, ["User was not found."]);
        var result = await users.DeleteAsync(user);
        return result.Succeeded ? (true, []) : Fail(result);
    }

    public async Task<IReadOnlyList<RoleDto>> GetRolesAsync(CancellationToken ct = default) =>
        await roles.Roles.OrderBy(role => role.Name).Select(role => new RoleDto(role.Id, role.Name!, role.Description,
            db.UserRoles.Count(link => link.RoleId == role.Id))).ToListAsync(ct);

    public async Task<(bool Succeeded, string[] Errors)> CreateRoleAsync(CreateRoleDto request, CancellationToken ct = default)
    {
        var role = new ApplicationRole { Name = request.Name.Trim(), Description = request.Description?.Trim() };
        var result = await roles.CreateAsync(role);
        return result.Succeeded ? (true, []) : Fail(result);
    }

    public async Task<(bool Succeeded, string[] Errors)> DeleteRoleAsync(int id, CancellationToken ct = default)
    {
        var role = await roles.FindByIdAsync(id.ToString());
        if (role is null) return (false, ["Role was not found."]);
        if (role.Name is "Admin" or "Customer" or "Technician") return (false, ["Built-in roles cannot be deleted."]); if (await db.UserRoles.AnyAsync(link => link.RoleId == id, ct)) return (false, ["Remove this role from all users before deleting it."]);
        var result = await roles.DeleteAsync(role);
        return result.Succeeded ? (true, []) : Fail(result);
    }

    private async Task<UserSummaryDto> MapAsync(ApplicationUser user) =>
        new(user.Id, user.FullName, user.Email ?? "", user.IsActive, (await users.GetRolesAsync(user)).ToArray(), user.CreatedOnUtc);
    private static (bool Succeeded, string[] Errors) Fail(IdentityResult result) => (false, result.Errors.Select(error => error.Description).ToArray());
}
