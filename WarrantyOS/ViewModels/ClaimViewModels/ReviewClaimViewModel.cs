using System.ComponentModel.DataAnnotations;

namespace WarrantyOS.ViewModels.ClaimViewModels;

public class ReviewClaimViewModel
{
    public int ClaimId { get; set; }
    public ClaimViewModel? Claim { get; set; }

    [StringLength(1000, ErrorMessage = "Max 1000 characters")]
    [Display(Name = "Rejection Reason")]
    public string? RejectionReason { get; set; }
}