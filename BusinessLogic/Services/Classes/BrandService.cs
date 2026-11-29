using BusinessLogic.DTOS;
using BusinessLogic.DTOS.BrandDtos;
using BusinessLogic.Factories;
using BusinessLogic.Services.Interfaces;
using DataAccess.Repositories.Interfaces;
namespace BusinessLogic.Services.Classes
{
    public class BrandService(IUnitOfWork unitOfWork) : IBrandService
    {
        public async Task<IEnumerable<BrandDto>> GetAllAsync()
        {
            var brands = await unitOfWork.Brands.GetAllWithModelsAsync();
            return brands.Select(b => b.ToDto());
        }

        public async Task<BrandDetailsDto?> GetDetailsAsync(int id)
        {
            var brand = await unitOfWork.Brands.GetWithModelsAsync(id);
            return brand?.ToDetailsDto();
        }

        public async Task<UpdateBrandDto?> GetForEditAsync(int id)
        {
            var brand = await unitOfWork.Brands.GetByIdAsync(id);
            return brand?.ToUpdateDto();
        }

        public async Task<ServiceResult> CreateAsync(CreateBrandDto dto)
        {
            var name = dto.BrandName.Trim();

            if (await unitOfWork.Brands.AnyAsync(b => b.BrandName.ToLower() == name.ToLower()))
                return ServiceResult.Fail("A brand with this name already exists.");
            dto.BrandName = name;
            await unitOfWork.Brands.AddAsync(dto.ToEntity());
            await unitOfWork.SaveChangesAsync();

            return ServiceResult.Success("Brand created successfully.");
        }

        public async Task<ServiceResult> UpdateAsync(UpdateBrandDto dto)
        {
            var brand = await unitOfWork.Brands.GetByIdAsync(dto.Id);
            if (brand is null)
                return ServiceResult.Fail("Brand not found.");

            var name = dto.BrandName.Trim();

            // if Update brand name to exist brand -> prevent update 
            if (await unitOfWork.Brands.AnyAsync(b => b.BrandName.ToLower() == name.ToLower() && b.Id != dto.Id))
                return ServiceResult.Fail("A brand with this name already exists.");
            dto.BrandName = name;
            dto.UpdateEntity(brand);
            unitOfWork.Brands.Update(brand);
            await unitOfWork.SaveChangesAsync();

            return ServiceResult.Success("Brand updated successfully.");
        }

        public async Task<ServiceResult> DeleteAsync(int id)
        {
            var brand = await unitOfWork.Brands.GetByIdAsync(id);
            if (brand is null)
                return ServiceResult.Fail("Brand not found.");

            if (await unitOfWork.ProductModels.HasModelsForBrandAsync(id))
                return ServiceResult.Fail("Cannot delete this brand because it has product models.");

            unitOfWork.Brands.Delete(brand);
            await unitOfWork.SaveChangesAsync();

            return ServiceResult.Success("Brand deleted successfully.");
        }
    }
}
