using BusinessLogic.DTOS;
using BusinessLogic.DTOS.ClaimDtos;
using BusinessLogic.DTOS.WarrantyDtos;
using BusinessLogic.Factories;
using BusinessLogic.Services.Interfaces;
using DataAccess.Enums;
using DataAccess.Repositories.Interfaces;

namespace BusinessLogic.Services.Classes;

public class ClaimService(IUnitOfWork unitOfWork, IWarrantyService warrantyService) : IClaimService
{

    #region Transitions Rules
    private static readonly Dictionary<ClaimStatus, ClaimStatus[]> AllowedTransitions = new()
    {
        [ClaimStatus.Pending] = [ClaimStatus.Accepted, ClaimStatus.Rejected],
        [ClaimStatus.Accepted] = [ClaimStatus.Assigned],
        [ClaimStatus.Assigned] = [ClaimStatus.InProgress],
        [ClaimStatus.InProgress] = [ClaimStatus.Completed],
        [ClaimStatus.Rejected] = [],
        [ClaimStatus.Completed] = []
    }; 
    #endregion

    #region Display
    public async Task<IEnumerable<ClaimDto>> GetAllAsync()
    {
        var claims = await unitOfWork.Claims.GetAllWithDetailsAsync();
        return claims.Select(c => c.ToDto());
    }

    public async Task<IEnumerable<ClaimDto>> GetByUserAsync(int userId)
    {
        var claims = await unitOfWork.Claims.GetByUserIdAsync(userId);
        return claims.Select(c => c.ToDto());
    }

    public async Task<ClaimDto?> GetDetailsAsync(int id)
    {
        var claim = await unitOfWork.Claims.GetWithDetailsAsync(id);
        return claim?.ToDto();
    } 
    #endregion

    #region Applay
    public Task<IEnumerable<ProductOptionDto>> GetProductOptionsAsync()
    => warrantyService.GetProductOptionsAsync();

    public Task<WarrantyValidationResult> CheckWarrantyAsync(int productId)
        => warrantyService.ValidateProductWarrantyAsync(productId);

    public async Task<ServiceResult> SubmitAsync(SubmitClaimDto dto)
    {
        if (string.IsNullOrWhiteSpace(dto.ProblemDescription))
            return ServiceResult.Fail("Problem description is required.");

        if (!await unitOfWork.Claims.UserExistsAsync(dto.UserID))
            return ServiceResult.Fail("User not found.");

        if (await unitOfWork.Products.GetByIdAsync(dto.ProductID) is null)
            return ServiceResult.Fail("Selected product does not exist.");

    
        var warranty = await warrantyService.ValidateProductWarrantyAsync(dto.ProductID);
        if (!warranty.IsValid)
            return ServiceResult.Fail($"Cannot submit claim. {warranty.Message}");

        var hasOpen = await unitOfWork.Claims.AnyAsync(c =>
            c.ProductID == dto.ProductID
            && c.ClaimStatus != ClaimStatus.Rejected
            && c.ClaimStatus != ClaimStatus.Completed);
        if (hasOpen)
            return ServiceResult.Fail("This product already has an open claim.");

        await unitOfWork.Claims.AddAsync(dto.ToEntity());
        await unitOfWork.SaveChangesAsync();

        return ServiceResult.Success("Claim submitted successfully.");
    }

    #endregion
   
    #region Review
    public async Task<ServiceResult> ReviewAsync(ReviewClaimDto dto)
    {
        var claim = await unitOfWork.Claims.GetByIdAsync(dto.ClaimId);
        if (claim is null)
            return ServiceResult.Fail("Claim not found.");

        if (claim.ClaimStatus != ClaimStatus.Pending)
            return ServiceResult.Fail("Only pending claims can be reviewed.");

        if (dto.Accept)
        {
            claim.ClaimStatus = ClaimStatus.Accepted;
            claim.RejectionReason = null;
        }
        else
        {
            if (string.IsNullOrWhiteSpace(dto.RejectionReason))
                return ServiceResult.Fail("Rejection reason is required.");

            claim.ClaimStatus = ClaimStatus.Rejected;
            claim.RejectionReason = dto.RejectionReason.Trim();
        }

        unitOfWork.Claims.Update(claim);
        await unitOfWork.SaveChangesAsync();

        return ServiceResult.Success(dto.Accept ? "Claim accepted." : "Claim rejected.");
    }
    #endregion

    #region Assign SC
    public async Task<IEnumerable<ServiceCenterOptionDto>> GetServiceCenterOptionsAsync()
    {
        var centers = await unitOfWork.Claims.GetServiceCentersAsync();
        return centers.Select(s => new ServiceCenterOptionDto { Id = s.ServiceCenterID, Name = s.CenterName });
    }

    public async Task<ServiceResult> AssignServiceCenterAsync(AssignServiceCenterDto dto)
    {
        var claim = await unitOfWork.Claims.GetByIdAsync(dto.ClaimId);
        if (claim is null)
            return ServiceResult.Fail("Claim not found.");

        if (claim.ClaimStatus != ClaimStatus.Accepted && claim.ClaimStatus != ClaimStatus.Assigned)
            return ServiceResult.Fail("A service center can only be assigned or changed before the repair starts.");

        if (!await unitOfWork.Claims.ServiceCenterExistsAsync(dto.ServiceCenterID))
            return ServiceResult.Fail("Service center not found.");

        if (claim.ServiceCenterID == dto.ServiceCenterID)
            return ServiceResult.Fail("This service center is already assigned to the claim.");

        var isReassign = claim.ClaimStatus == ClaimStatus.Assigned;

        claim.ServiceCenterID = dto.ServiceCenterID;
        claim.ClaimStatus = ClaimStatus.Assigned;

        unitOfWork.Claims.Update(claim);
        await unitOfWork.SaveChangesAsync();

        return ServiceResult.Success(isReassign
            ? "Service center changed successfully."
            : "Service center assigned. The claim was transferred.");
    }
    #endregion

    #region Update Status
    public async Task<ServiceResult> UpdateStatusAsync(int claimId, ClaimStatus newStatus)
    {
        var claim = await unitOfWork.Claims.GetByIdAsync(claimId);
        if (claim is null)
            return ServiceResult.Fail("Claim not found.");

        if (!AllowedTransitions[claim.ClaimStatus].Contains(newStatus))
            return ServiceResult.Fail($"Cannot change status from {claim.ClaimStatus} to {newStatus}.");

        claim.ClaimStatus = newStatus;
        unitOfWork.Claims.Update(claim);
        await unitOfWork.SaveChangesAsync();

        return ServiceResult.Success($"Claim status updated to {newStatus}.");
    } 
    #endregion
}