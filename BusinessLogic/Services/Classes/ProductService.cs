using System;
using System.Collections.Generic;
using System.Text;

using BusinessLogic.DTOS;
using BusinessLogic.DTOS.ProductDtos;
using BusinessLogic.Factories;
using BusinessLogic.Services.Interfaces;
using DataAccess.Repositories.Interfaces;

namespace BusinessLogic.Services.Classes
{
    public class ProductService(IUnitOfWork unitOfWork) : IProductService
    {
        public async Task<IEnumerable<ProductDto>> GetAllAsync(int ownerId)
        {
            var products = await unitOfWork.Products.GetAllByOwnerAsync(ownerId);
            return products.Select(p => p.ToDto());
        }

        public async Task<ProductDetailsDto?> GetDetailsAsync(int id, int ownerId)
        {
            var product = await unitOfWork.Products.GetByIdForOwnerAsync(id, ownerId);
            return product?.ToDetailsDto();
        }

        public async Task<UpdateProductDto?> GetForEditAsync(int id, int ownerId)
        {
            var product = await unitOfWork.Products.GetByIdAsync(id);
            // لو المنتج مش بتاع المستخدم بنرجع null كأنه مش موجود
            if (product is null || product.CurrentOwnerId != ownerId) return null;
            return product.ToUpdateDto();
        }

        public async Task<ServiceResult> CreateAsync(CreateProductDto dto, int ownerId)
        {
            if (dto.PurchaseDate.Date > DateTime.Today)
                return ServiceResult.Fail("Purchase date cannot be in the future.");

            if (!await unitOfWork.ProductModels.AnyAsync(m => m.Id == dto.ProductModelId))
                return ServiceResult.Fail("Selected product model does not exist.");

            var serial = dto.SerialNumber.Trim();
            if (await unitOfWork.Products.SerialExistsAsync(ownerId, serial))
                return ServiceResult.Fail("You already registered a product with this serial number.");

            await unitOfWork.Products.AddAsync(dto.ToEntity(ownerId));
            await unitOfWork.SaveChangesAsync();

            return ServiceResult.Success("Product created successfully.");
        }

        public async Task<ServiceResult> UpdateAsync(UpdateProductDto dto, int ownerId)
        {
            var product = await unitOfWork.Products.GetByIdAsync(dto.Id);
            if (product is null || product.CurrentOwnerId != ownerId)
                return ServiceResult.Fail("Product not found.");

            if (dto.PurchaseDate.Date > DateTime.Today)
                return ServiceResult.Fail("Purchase date cannot be in the future.");

            if (!await unitOfWork.ProductModels.AnyAsync(m => m.Id == dto.ProductModelId))
                return ServiceResult.Fail("Selected product model does not exist.");

            var serial = dto.SerialNumber.Trim();
            if (await unitOfWork.Products.SerialExistsAsync(ownerId, serial, dto.Id))
                return ServiceResult.Fail("You already registered a product with this serial number.");

            dto.UpdateEntity(product, ownerId);
            unitOfWork.Products.Update(product);
            await unitOfWork.SaveChangesAsync();

            return ServiceResult.Success("Product updated successfully.");
        }

        public async Task<ServiceResult> DeleteAsync(int id, int ownerId)
        {
            var product = await unitOfWork.Products.GetByIdAsync(id);
            if (product is null || product.CurrentOwnerId != ownerId)
                return ServiceResult.Fail("Product not found.");

            unitOfWork.Products.Delete(product);
            await unitOfWork.SaveChangesAsync();

            return ServiceResult.Success("Product deleted successfully.");
        }

        public async Task<PublicProductDto?> GetPublicAsync(string token)
        {
            if (string.IsNullOrWhiteSpace(token) || token.Length > 64) return null;

            var product = await unitOfWork.Products.GetByPublicTokenAsync(token);
            return product?.ToPublicDto();
        }
    }
}
