using BusinessLogic.DTOS;
using BusinessLogic.DTOS.ProductModelDtos;

namespace BusinessLogic.Services.Interfaces
{
    public interface IProductModelService
    {
        Task<IEnumerable<ProductModelDto>> GetAllAsync();
        Task<ProductModelDto?> GetDetailsAsync(int id);
        Task<UpdateProductModelDto?> GetForEditAsync(int id);
        Task<IEnumerable<BrandOptionDto>> GetBrandOptionsAsync();
        Task<ServiceResult> CreateAsync(CreateProductModelDto dto);
        Task<ServiceResult> UpdateAsync(UpdateProductModelDto dto);
        Task<ServiceResult> DeleteAsync(int id);
    }
}
