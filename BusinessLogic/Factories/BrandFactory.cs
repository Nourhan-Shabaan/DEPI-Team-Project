using BusinessLogic.DTOS.BrandDtos;
using DataAccess.Models;
namespace BusinessLogic.Factories;
public static class BrandFactory
{

    #region Entity -> BrandDto
    public static BrandDto ToDto(this Brand brand) => new()
    {
        Id = brand.Id,
        BrandName = brand.BrandName,
        Description = brand.Description,
        ModelsCount = brand.ProductModels.Count
    }; 
    #endregion


    #region Entity -> BrandDetailsDto 
    public static BrandDetailsDto ToDetailsDto(this Brand brand) => new()
    {
        Id = brand.Id,
        BrandName = brand.BrandName,
        Description = brand.Description,
        CreatedOn = brand.CreatedOn,
        ModifiedOn = brand.ModifiedOn,
        ProductModels = brand.ProductModels
       .Select(m => new ProductModelSummaryDto
       {
           Id = m.Id,
           ModelName = m.ModelName,
           Category = m.Category
       })
       .ToList()
    };
    #endregion


    #region CreateBrandDto -> Entity
    public static Brand ToEntity(this CreateBrandDto dto) => new()
    {
        BrandName = dto.BrandName.Trim(),
        Description = dto.Description?.Trim()
    };
    #endregion


    #region  UpdateBrandDto -> Entity
    public static void UpdateEntity(this UpdateBrandDto dto, Brand brand)
    {
        brand.BrandName = dto.BrandName.Trim();
        brand.Description = dto.Description?.Trim();
    }
    #endregion


    #region Entity -> UpdateBrandDto
    public static UpdateBrandDto ToUpdateDto(this Brand brand) => new()
    {
        Id = brand.Id,
        BrandName = brand.BrandName,
        Description = brand.Description
    }; 
    #endregion
}