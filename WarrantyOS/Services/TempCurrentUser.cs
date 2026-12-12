using BusinessLogic.Services.Interfaces;

namespace WarrantyOS.Services;

// مؤقت: يتبدّل بنسخة بتقرأ من الـ Login (Claims) لما الشخص 1 يخلص
public class TempCurrentUser : ICurrentUser
{
    public int? UserId => 1;
    public bool IsAdmin => true;
}