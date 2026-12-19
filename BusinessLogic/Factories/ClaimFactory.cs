using BusinessLogic.DTOS.ClaimDtos;
using DataAccess.Enums;
using DataAccess.Models;

namespace BusinessLogic.Factories;

public static class ClaimFactory
{

    #region Entity -> ClaimDto
    public static ClaimDto ToDto(this WarrantyClaim c) => new()
    {
        Id = c.Id,
        SubmissionDate = c.SubmissionDate,
        ProblemDescription = c.ProblemDescription,
        ClaimStatus = c.ClaimStatus.ToString(),
        Priority = c.Priority.ToString(),
        RejectionReason = c.RejectionReason,

        ProductID = c.ProductID,
        ProductName = c.Product?.ProductName ?? string.Empty,
        SerialNumber = c.Product?.SerialNumber ?? string.Empty,
        BrandName = c.Product?.ProductModel?.Brand?.BrandName ?? string.Empty,
        ModelName = c.Product?.ProductModel?.ModelName ?? string.Empty,
        ImagePath = c.Product?.ImagePath,

        UserID = c.UserID,
        UserName = c.User?.FullName ?? string.Empty,

        ServiceCenterID = c.ServiceCenterID,
        ServiceCenterName = c.ServiceCenter?.CenterName,

        CreatedOn = c.CreatedOn,
        ModifiedOn = c.ModifiedOn
    };
    #endregion

    #region SubmitClaimDto -> Entity
    // init statue Pending
    public static WarrantyClaim ToEntity(this SubmitClaimDto dto) => new()
    {
        ProductID = dto.ProductID,
        UserID = dto.UserID,
        ProblemDescription = dto.ProblemDescription.Trim(),
        Priority = dto.Priority,
        ClaimStatus = ClaimStatus.Pending,
        SubmissionDate = DateTime.Now
    }; 
    #endregion
}