using BusinessLogic.DTOS;
using BusinessLogic.DTOS.WarrantyDtos;

namespace BusinessLogic.Services.Interfaces
{
    public interface IWarrantyService
    {
        Task<IEnumerable<ProductOptionDto>> GetProductOptionsAsync();
        Task<IEnumerable<WarrantyDto>> GetAllAsync();
        Task<WarrantyDto?> GetDetailsAsync(int id);
        Task<UpdateWarrantyDto?> GetForEditAsync(int id);
        Task<ServiceResult> CreateAsync(CreateWarrantyDto dto);
        Task<ServiceResult> UpdateAsync(UpdateWarrantyDto dto);
        Task<ServiceResult> DeleteAsync(int id);

        // for Claims 
        Task<WarrantyValidationResult> ValidateProductWarrantyAsync(int productId, DateTime? onDate = null);
    }
}
