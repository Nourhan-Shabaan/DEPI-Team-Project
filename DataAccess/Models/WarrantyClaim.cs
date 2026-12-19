using UserAdministration.DataAccess.Models;

namespace DataAccess.Models;

public class WarrantyClaim : BaseEntity
{
    public DateTime SubmissionDate { get; set; }
    public string ProblemDescription { get; set; } = string.Empty;
    public ClaimStatus ClaimStatus { get; set; } = ClaimStatus.Pending;
    public Priority Priority { get; set; } = Priority.Medium;
    public string? RejectionReason { get; set; }

    #region Product -> WarrantyClaim
    public int ProductID { get; set; }
    public Product Product { get; set; } = null!;
    #endregion

    #region User -> WarrantyClaim
    public int UserID { get; set; }
    public ApplicationUser User { get; set; } = null!;
    #endregion

    #region ServiceCenter -> WarrantyClaim
    // Nullable -> بيتعين بعد قبول الطلب
    public int? ServiceCenterID { get; set; }
    public ServiceCenter? ServiceCenter { get; set; }
    #endregion
}