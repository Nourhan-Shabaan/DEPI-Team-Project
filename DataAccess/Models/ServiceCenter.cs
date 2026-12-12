namespace DataAccess.Models;
public class ServiceCenter
{
    public int ServiceCenterID { get; set; }
    public string CenterName { get; set; } = "";
    public string? PhoneNumber { get; set; }
    public string? Email { get; set; }
    public string? CenterStatus { get; set; }
    public string? Country { get; set; }
    public string? City { get; set; }
    public string? Street { get; set; }
}