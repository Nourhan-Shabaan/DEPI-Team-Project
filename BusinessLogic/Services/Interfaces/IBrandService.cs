using BusinessLogic.DTOS;
using BusinessLogic.DTOS.BrandDtos;

namespace BusinessLogic.Services.Interfaces
{
    public interface IBrandService
    {
        Task<IEnumerable<BrandDto>> GetAllAsync();
        Task<BrandDetailsDto?> GetDetailsAsync(int id);
        Task<UpdateBrandDto?> GetForEditAsync(int id);
        Task<ServiceResult> CreateAsync(CreateBrandDto dto);
        Task<ServiceResult> UpdateAsync(UpdateBrandDto dto);
        Task<ServiceResult> DeleteAsync(int id);
    }
}
