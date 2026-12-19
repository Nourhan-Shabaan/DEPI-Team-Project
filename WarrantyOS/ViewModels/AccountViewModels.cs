using System.ComponentModel.DataAnnotations;
using UserAdministration.BusinessLogic.DTOs;

namespace UserAdministration.WarrantyOS.ViewModels;

public sealed class LoginViewModel
{
    [Required, EmailAddress] public string Email { get; set; } = "";
    [Required, DataType(DataType.Password)] public string Password { get; set; } = "";
    [Display(Name = "Remember me")] public bool RememberMe { get; set; }
}

public sealed class RegisterViewModel
{
    [Required, StringLength(120, MinimumLength = 2)] [Display(Name = "Full name")] public string FullName { get; set; } = "";
    [Required, EmailAddress, StringLength(256)] public string Email { get; set; } = "";
    [Required, StringLength(100, MinimumLength = 8), DataType(DataType.Password)] public string Password { get; set; } = "";
    [Required, DataType(DataType.Password), Compare(nameof(Password))] [Display(Name = "Confirm password")] public string ConfirmPassword { get; set; } = "";
}

public sealed class ProfileViewModel
{
    [Required, StringLength(120, MinimumLength = 2)] [Display(Name = "Full name")] public string FullName { get; set; } = "";
    [EmailAddress] public string Email { get; set; } = "";
    [Phone, StringLength(30)] [Display(Name = "Phone number")] public string? PhoneNumber { get; set; }
    public string? ProfileImagePath { get; set; }
    [Display(Name = "Profile photo")] public IFormFile? Photo { get; set; }
}

public sealed class AdminUserViewModel
{
    public int? Id { get; set; }
    [Required, StringLength(120, MinimumLength = 2)] [Display(Name = "Full name")] public string FullName { get; set; } = "";
    [Required, EmailAddress] public string Email { get; set; } = "";
    [DataType(DataType.Password), StringLength(100, MinimumLength = 8)] public string? Password { get; set; }
    public bool IsActive { get; set; } = true;
    public List<string> SelectedRoles { get; set; } = [];
    public List<string> AvailableRoles { get; set; } = [];
}

public sealed class CreateRoleViewModel
{
    [Required, StringLength(40, MinimumLength = 2), RegularExpression("^[a-zA-Z][a-zA-Z0-9 _-]*$")] public string Name { get; set; } = "";
    [StringLength(250)] public string? Description { get; set; }
}

public sealed record DashboardActivityDay(string Label, int Count, int Height);

public sealed class AdminDashboardViewModel
{
    public int TotalUsers { get; init; }
    public int ActiveUsers { get; init; }
    public int DisabledUsers { get; init; }
    public int TotalRoles { get; init; }
    public int AdminUsers { get; init; }
    public IReadOnlyList<RoleDto> Roles { get; init; } = [];
    public IReadOnlyList<UserSummaryDto> RecentUsers { get; init; } = [];
    public IReadOnlyList<DashboardActivityDay> RegistrationActivity { get; init; } = [];
}
