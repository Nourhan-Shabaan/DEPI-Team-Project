using BusinessLogic.DTOS;
using BusinessLogic.DTOS.ClaimDtos;
using BusinessLogic.DTOS.WarrantyDtos;
using DataAccess.Enums;

namespace BusinessLogic.Services.Interfaces;

public interface IClaimService
{
   
    Task<IEnumerable<ClaimDto>> GetAllAsync();                      
    Task<IEnumerable<ClaimDto>> GetByUserAsync(int userId);          
    Task<ClaimDto?> GetDetailsAsync(int id);

    
    Task<IEnumerable<ProductOptionDto>> GetProductOptionsAsync();    // Dropdown المنتجات
    Task<WarrantyValidationResult> CheckWarrantyAsync(int productId); 
    Task<ServiceResult> SubmitAsync(SubmitClaimDto dto);

    
    Task<ServiceResult> ReviewAsync(ReviewClaimDto dto);             
    Task<IEnumerable<ServiceCenterOptionDto>> GetServiceCenterOptionsAsync();
    Task<ServiceResult> AssignServiceCenterAsync(AssignServiceCenterDto dto);

    
    Task<ServiceResult> UpdateStatusAsync(int claimId, ClaimStatus newStatus);
}