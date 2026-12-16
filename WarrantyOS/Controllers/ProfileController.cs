using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using UserAdministration.DataAccess.Models;
using UserAdministration.WarrantyOS.ViewModels;

namespace UserAdministration.WarrantyOS.Controllers;

[Authorize]
public sealed class ProfileController(UserManager<ApplicationUser> users, IWebHostEnvironment environment) : Controller
{
    public async Task<IActionResult> Index()
    {
        var user = await users.GetUserAsync(User);
        if (user is null) return Challenge();
        return View(new ProfileViewModel { FullName = user.FullName, Email = user.Email ?? "", PhoneNumber = user.PhoneNumber, ProfileImagePath = user.ProfileImagePath });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Index(ProfileViewModel model)
    {
        var user = await users.GetUserAsync(User);
        if (user is null) return Challenge();
        if (!ModelState.IsValid) return View(Rebuild(model, user));
        var oldImagePath = user.ProfileImagePath;
        string? newImagePath = null;
        if (model.Photo is { Length: > 0 } photo)
        {
            if (photo.Length > 2 * 1024 * 1024)
            { ModelState.AddModelError(nameof(model.Photo), "Choose an image smaller than 2 MB."); return View(Rebuild(model, user)); }
            var extension = await GetImageExtensionAsync(photo);
            if (extension is null)
            { ModelState.AddModelError(nameof(model.Photo), "Use a valid PNG, JPEG or WebP image."); return View(Rebuild(model, user)); }
            var folder = Path.Combine(environment.WebRootPath ?? Path.Combine(environment.ContentRootPath, "wwwroot"), "uploads", "users");
            Directory.CreateDirectory(folder);
            var fileName = $"{user.Id}_{Guid.NewGuid():N}{extension}";
            var filePath = Path.Combine(folder, fileName);
            await using (var stream = System.IO.File.Create(filePath)) await photo.CopyToAsync(stream);
            newImagePath = $"/uploads/users/{fileName}";
        }
        user.FullName = model.FullName.Trim();
        user.PhoneNumber = model.PhoneNumber?.Trim();
        if (newImagePath is not null) user.ProfileImagePath = newImagePath;
        var result = await users.UpdateAsync(user);
        if (result.Succeeded)
        {
            if (newImagePath is not null) DeleteOwnedPhoto(user.Id, oldImagePath);
            TempData["Success"] = "Profile updated.";
            return RedirectToAction(nameof(Index));
        }
        if (newImagePath is not null) DeleteOwnedPhoto(user.Id, newImagePath);
        foreach (var error in result.Errors) ModelState.AddModelError(string.Empty, error.Description);
        return View(Rebuild(model, user));
    }

    private static ProfileViewModel Rebuild(ProfileViewModel model, ApplicationUser user)
    { model.Email = user.Email ?? ""; model.ProfileImagePath = user.ProfileImagePath; return model; }

    private static async Task<string?> GetImageExtensionAsync(IFormFile photo)
    {
        var signature = new byte[12];
        await using var stream = photo.OpenReadStream();
        var read = await stream.ReadAsync(signature);
        if (read >= 8 && signature.AsSpan(0, 8).SequenceEqual(new byte[] { 137, 80, 78, 71, 13, 10, 26, 10 })) return ".png";
        if (read >= 3 && signature[0] == 0xff && signature[1] == 0xd8 && signature[2] == 0xff) return ".jpg";
        if (read >= 12 && signature[0] == 'R' && signature[1] == 'I' && signature[2] == 'F' && signature[3] == 'F' && signature[8] == 'W' && signature[9] == 'E' && signature[10] == 'B' && signature[11] == 'P') return ".webp";
        return null;
    }

    private void DeleteOwnedPhoto(int userId, string? path)
    {
        if (string.IsNullOrWhiteSpace(path)) return;
        var fileName = Path.GetFileName(path);
        if (!fileName.StartsWith($"{userId}_", StringComparison.Ordinal)) return;
        var filePath = Path.Combine(environment.WebRootPath ?? Path.Combine(environment.ContentRootPath, "wwwroot"), "uploads", "users", fileName);
        if (System.IO.File.Exists(filePath)) System.IO.File.Delete(filePath);
    }
}
