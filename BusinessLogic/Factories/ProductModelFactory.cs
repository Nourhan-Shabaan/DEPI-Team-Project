using BusinessLogic.DTOS.ProductModelDtos;
using DataAccess.Models;
namespace BusinessLogic.Factories
{
    public static class ProductModelFactory
    {
        
        #region Entity -> ProductModelDto
        public static ProductModelDto ToDto(this ProductModel m) => new()
        {
            Id = m.Id,
            ModelName = m.ModelName,
            Description = m.Description,
            Category = m.Category,
            BrandID = m.BrandID,
            BrandName = m.Brand?.BrandName ?? string.Empty,
            CreatedOn = m.CreatedOn,
            ModifiedOn = m.ModifiedOn
        };
        #endregion


        #region CreateProductModelDto -> Entity
        public static ProductModel ToEntity(this CreateProductModelDto dto) => new()
        {
            ModelName = dto.ModelName.Trim(),
            Description = dto.Description?.Trim(),
            Category = dto.Category.Trim(),
            BrandID = dto.BrandID
        };
        #endregion


        #region  Entity -> UpdateProductModelDto [get data to form]
        public static UpdateProductModelDto ToUpdateDto(this ProductModel m) => new()
        {
            Id = m.Id,
            ModelName = m.ModelName,
            Description = m.Description,
            Category = m.Category,
            BrandID = m.BrandID
        };
        #endregion


        #region UpdateProductModelDto -> Entity [submit form]
        public static void UpdateEntity(this UpdateProductModelDto dto, ProductModel m)
        {
            m.ModelName = dto.ModelName.Trim();
            m.Description = dto.Description?.Trim();
            m.Category = dto.Category.Trim();
            m.BrandID = dto.BrandID;
        } 
        #endregion
    }
}
