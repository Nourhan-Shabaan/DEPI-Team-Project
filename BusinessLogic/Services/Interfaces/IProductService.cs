using System;
using System.Collections.Generic;
using System.Text;

using BusinessLogic.DTOS;
using BusinessLogic.DTOS.ProductDtos;

namespace BusinessLogic.Services.Interfaces
{
    public interface IProductService
    {
        Task<IEnumerable<ProductDto>> GetAllAsync(int ownerId);
        Task<ProductDetailsDto?> GetDetailsAsync(int id, int ownerId);
        Task<UpdateProductDto?> GetForEditAsync(int id, int ownerId);
        Task<ServiceResult> CreateAsync(CreateProductDto dto, int ownerId);
        Task<ServiceResult> UpdateAsync(UpdateProductDto dto, int ownerId);
        Task<ServiceResult> DeleteAsync(int id, int ownerId);
        Task<PublicProductDto?> GetPublicAsync(string token);
    }
}
