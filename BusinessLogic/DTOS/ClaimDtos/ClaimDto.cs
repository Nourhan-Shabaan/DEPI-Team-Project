namespace BusinessLogic.DTOS.ClaimDtos;

public class ClaimDto
{
    public int Id { get; set; }
    public DateTime SubmissionDate { get; set; }
    public string ProblemDescription { get; set; } = string.Empty;
    public string ClaimStatus { get; set; } = string.Empty;
    public string Priority { get; set; } = string.Empty;
    public string? RejectionReason { get; set; }

    // prod
    public int ProductID { get; set; }
    public string ProductName { get; set; } = string.Empty;
    public string SerialNumber { get; set; } = string.Empty;
    public string BrandName { get; set; } = string.Empty;
    public string ModelName { get; set; } = string.Empty;
    public string? ImagePath { get; set; }

    // cust
    public int UserID { get; set; }
    public string UserName { get; set; } = string.Empty;

    //ServiceCenter -> M B NULL
    public int? ServiceCenterID { get; set; }
    public string? ServiceCenterName { get; set; }

    public DateTime? CreatedOn { get; set; }
    public DateTime? ModifiedOn { get; set; }
}