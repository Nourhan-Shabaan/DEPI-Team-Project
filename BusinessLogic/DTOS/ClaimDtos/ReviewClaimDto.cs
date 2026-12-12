namespace BusinessLogic.DTOS.ClaimDtos;
public class ReviewClaimDto
{
    public int ClaimId { get; set; }
    public bool Accept { get; set; }
    public string? RejectionReason { get; set; }
}