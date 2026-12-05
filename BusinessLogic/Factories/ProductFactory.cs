using System;
using System.Collections.Generic;
using System.Text;

using BusinessLogic.DTOS.ProductDtos;
using DataAccess.Models;

namespace BusinessLogic.Factories;

public static class ProductFactory
{
    #region Entity -> ProductDto
    public static ProductDto ToDto(this Product p) => new()
    {
        Id = p.Id,
        Name = p.Name,
        SerialNumber = p.SerialNumber,
        PurchaseDate = p.PurchaseDate,
        BrandName = p.ProductModel.Brand.BrandName,
        ModelName = p.ProductModel.ModelName
    };
    #endregion
    #region Entity -> PublicProductDto
    public static PublicProductDto ToPublicDto(this Product p) => new()
    {
        Name = p.Name,
        BrandName = p.ProductModel.Brand.BrandName,
        ModelName = p.ProductModel.ModelName,
        Category = p.ProductModel.Category,
        MaskedSerial = MaskSerial(p.SerialNumber),
        RegisteredOn = p.CreatedOn
    };

    // بنخفي الرقم التسلسلي ونسيب آخر 4 بس
    private static string MaskSerial(string serial)
        => serial.Length <= 4
            ? new string('*', serial.Length)
            : new string('*', serial.Length - 4) + serial[^4..];
    #endregion

    #region Entity -> ProductDetailsDto
    public static ProductDetailsDto ToDetailsDto(this Product p) => new()
    {
        Id = p.Id,
        Name = p.Name,
        SerialNumber = p.SerialNumber,
        PurchaseDate = p.PurchaseDate,
        BrandName = p.ProductModel.Brand.BrandName,
        ModelName = p.ProductModel.ModelName,
        Category = p.ProductModel.Category,
        PublicToken = p.Passport?.PublicToken,
        DocumentsCount = p.Documents.Count,
        CreatedOn = p.CreatedOn,
        ModifiedOn = p.ModifiedOn
    };
    #endregion


    #region CreateProductDto -> Entity
    // بنعمل الـ Passport تلقائي مع المنتج
    public static Product ToEntity(this CreateProductDto dto, int ownerId) => new()
    {
        Name = dto.Name.Trim(),
        SerialNumber = dto.SerialNumber.Trim(),
        PurchaseDate = dto.PurchaseDate,
        ProductModelId = dto.ProductModelId,
        CurrentOwnerId = ownerId,
        CreatedBy = ownerId,
        Passport = new ProductPassport { CreatedBy = ownerId }
    };
    #endregion

    #region UpdateProductDto -> Entity
    public static void UpdateEntity(this UpdateProductDto dto, Product p, int ownerId)
    {
        p.Name = dto.Name.Trim();
        p.SerialNumber = dto.SerialNumber.Trim();
        p.PurchaseDate = dto.PurchaseDate;
        p.ProductModelId = dto.ProductModelId;
        p.ModifiedBy = ownerId;
    }
    #endregion

    #region Entity -> UpdateProductDto
    public static UpdateProductDto ToUpdateDto(this Product p) => new()
    {
        Id = p.Id,
        Name = p.Name,
        SerialNumber = p.SerialNumber,
        PurchaseDate = p.PurchaseDate,
        ProductModelId = p.ProductModelId
    };
    #endregion
}
