using UserAdministration.BusinessLogic.DTOs;

namespace UserAdministration.BusinessLogic.Services;

public interface IUserAdministrationService
{
    Task<IReadOnlyList<UserSummaryDto>> GetUsersAsync(CancellationToken cancellationToken = default);
    Task<UserSummaryDto?> GetUserAsync(int id, CancellationToken cancellationToken = default);
    Task<(bool Succeeded, string[] Errors)> RegisterAsync(RegisterDto request, CancellationToken cancellationToken = default);
    Task<(bool Succeeded, string[] Errors)> UpdateUserAsync(UpdateUserDto request, CancellationToken cancellationToken = default);
    Task<(bool Succeeded, string[] Errors)> SetActiveAsync(int id, bool active, CancellationToken cancellationToken = default);
    Task<(bool Succeeded, string[] Errors)> DeleteUserAsync(int id, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<RoleDto>> GetRolesAsync(CancellationToken cancellationToken = default);
    Task<(bool Succeeded, string[] Errors)> CreateRoleAsync(CreateRoleDto request, CancellationToken cancellationToken = default);
    Task<(bool Succeeded, string[] Errors)> DeleteRoleAsync(int id, CancellationToken cancellationToken = default);
}
