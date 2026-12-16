using Microsoft.AspNetCore.Identity;

namespace UserAdministration.DataAccess.Models;

public sealed class ApplicationRole : IdentityRole<int>
{
    public string? Description { get; set; }
}
