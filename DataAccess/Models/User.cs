namespace DataAccess.Models
{
    public class User
    {
        public int UserID { get; set; }
        public string FullName { get; set; } = "";
        public string Email { get; set; } = "";
        public string PasswordHash { get; set; } = "";
        public string? PhoneNumber { get; set; }
        public string? PhotoFileName { get; set; }
        public bool IsActive { get; set; } = true;
        public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;

        // Changing this value signs the user out everywhere (disable, role or password change).
        public string SecurityStamp { get; set; } = Guid.NewGuid().ToString("N");
        public int FailedLoginCount { get; set; }
        public DateTime? LockoutEndUtc { get; set; }
    }
}
