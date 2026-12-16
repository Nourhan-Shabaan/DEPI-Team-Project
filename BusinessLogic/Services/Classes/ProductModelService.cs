using BusinessLogic.DTOS;
using BusinessLogic.DTOS.ProductModelDtos;
using BusinessLogic.Factories;
using BusinessLogic.Services.Interfaces;
using DataAccess.Repositories.Interfaces;
namespace BusinessLogic.Services.Classes
{
    public class ProductModelService(IUnitOfWork unitOfWork) : IProductModelService
    {
        #region Index
        public async Task<IEnumerable<ProductModelDto>> GetAllAsync()
        {
            var models = await unitOfWork.ProductModels.GetAllWithBrandAsync();
            return models.Select(m => m.ToDto());
        }
        #endregion

        #region Details
        public async Task<ProductModelDto?> GetDetailsAsync(int id)
        {
            var model = await unitOfWork.ProductModels.GetWithBrandAsync(id);
            return model?.ToDto();
        }
        #endregion


        #region Edit [Fetch]
        public async Task<UpdateProductModelDto?> GetForEditAsync(int id)
        {
            var model = await unitOfWork.ProductModels.GetByIdAsync(id);
            return model?.ToUpdateDto();
        }
        #endregion

        #region Brand Options
        public async Task<IEnumerable<BrandOptionDto>> GetBrandOptionsAsync()
        {
            var brands = await unitOfWork.Brands.GetAllAsync();
            return brands
                .OrderBy(b => b.BrandName)
                .Select(b => new BrandOptionDto { Id = b.Id, BrandName = b.BrandName });
        }
        #endregion

        #region Add Model
        public async Task<ServiceResult> CreateAsync(CreateProductModelDto dto)
        {

            if (await unitOfWork.Brands.GetByIdAsync(dto.BrandID) is null)
                return ServiceResult.Fail("Selected brand does not exist.");

            var name = dto.ModelName.Trim();

            // No Repeat M in same B
            if (await unitOfWork.ProductModels.AnyAsync(m =>
                    m.BrandID == dto.BrandID && m.ModelName.ToLower() == name.ToLower()))
                return ServiceResult.Fail("This brand already has a model with the same name.");

            await unitOfWork.ProductModels.AddAsync(dto.ToEntity());
            await unitOfWork.SaveChangesAsync();

            return ServiceResult.Success("Product model created successfully.");
        }
        #endregion


        #region Edit
        public async Task<ServiceResult> UpdateAsync(UpdateProductModelDto dto)
        {
            var model = await unitOfWork.ProductModels.GetByIdAsync(dto.Id);
            if (model is null)
                return ServiceResult.Fail("Product model not found.");

            if (await unitOfWork.Brands.GetByIdAsync(dto.BrandID) is null)
                return ServiceResult.Fail("Selected brand does not exist.");

            var name = dto.ModelName.Trim();

            if (await unitOfWork.ProductModels.AnyAsync(m =>
                    m.BrandID == dto.BrandID && m.ModelName.ToLower() == name.ToLower() && m.Id != dto.Id))
                return ServiceResult.Fail("This brand already has a model with the same name.");

            dto.UpdateEntity(model);
            unitOfWork.ProductModels.Update(model);
            await unitOfWork.SaveChangesAsync();

            return ServiceResult.Success("Product model updated successfully.");
        }
        #endregion

        #region Delete [not complete]
        public async Task<ServiceResult> DeleteAsync(int id)
        {
            var model = await unitOfWork.ProductModels.GetByIdAsync(id);
            if (model is null)
                return ServiceResult.Fail("Product model not found.");

            if (await unitOfWork.ProductModels.HasProductsAsync(id))
                return ServiceResult.Fail("Cannot delete this model because it has products.");

            unitOfWork.ProductModels.Delete(model);
            await unitOfWork.SaveChangesAsync();

            return ServiceResult.Success("Product model deleted successfully.");
        }
        #endregion
    }
}
