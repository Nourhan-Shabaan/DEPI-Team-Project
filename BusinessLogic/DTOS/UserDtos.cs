namespace UserAdministration.BusinessLogic.DTOs;

public sealed record UserSummaryDto(int Id, string FullName, string Email, bool IsActive, IReadOnlyList<string> Roles, DateTime CreatedOnUtc);
public sealed record RegisterDto(string FullName, string Email, string Password);
public sealed record UpdateUserDto(int Id, string FullName, string Email, bool IsActive, IReadOnlyList<string> Roles);
public sealed record RoleDto(int Id, string Name, string? Description, int UserCount);
public sealed record CreateRoleDto(string Name, string? Description);
