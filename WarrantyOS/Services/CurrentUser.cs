using System.Security.Claims;
using BusinessLogic.Services.Interfaces;

namespace WarrantyOS.Services;

public class CurrentUser(IHttpContextAccessor httpContextAccessor) : ICurrentUser
{
    public int? UserId
    {
        get
        {
            var idValue = httpContextAccessor.HttpContext?.User.FindFirstValue(ClaimTypes.NameIdentifier);
            return int.TryParse(idValue, out var id) ? id : null;
        }
    }

    public bool IsAdmin => httpContextAccessor.HttpContext?.User.IsInRole("Admin") ?? false;
}