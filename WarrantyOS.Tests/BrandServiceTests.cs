using BusinessLogic.DTOS.BrandDtos;
using BusinessLogic.Services.Classes;
using DataAccess.Models;
using Xunit;

namespace WarrantyOS.Tests;

public class BrandServiceTests
{
    // ---------- Create ----------
    [Fact]
    public async Task Create_ValidBrand_Succeeds()
    {
        using var context = TestHelper.CreateContext();
        var service = new BrandService(TestHelper.CreateUnitOfWork(context));

        var result = await service.CreateAsync(new CreateBrandDto { BrandName = "Samsung" });

        Assert.True(result.Succeeded);
        Assert.Single(context.Brands);
    }

    [Fact]
    public async Task Create_DuplicateName_Fails()
    {
        using var context = TestHelper.CreateContext();
        var service = new BrandService(TestHelper.CreateUnitOfWork(context));
        await service.CreateAsync(new CreateBrandDto { BrandName = "LG" });

        var result = await service.CreateAsync(new CreateBrandDto { BrandName = "LG" });

        Assert.False(result.Succeeded);
        Assert.Single(context.Brands);
    }

    [Fact]
    public async Task Create_DuplicateNameDifferentCase_Fails()
    {
        using var context = TestHelper.CreateContext();
        var service = new BrandService(TestHelper.CreateUnitOfWork(context));
        await service.CreateAsync(new CreateBrandDto { BrandName = "LG" });

        var result = await service.CreateAsync(new CreateBrandDto { BrandName = "lg" });

        Assert.False(result.Succeeded);
    }

    // ---------- Update ----------
    [Fact]
    public async Task Update_ChangesName()
    {
        using var context = TestHelper.CreateContext();
        var service = new BrandService(TestHelper.CreateUnitOfWork(context));
        await service.CreateAsync(new CreateBrandDto { BrandName = "Sony" });
        var id = context.Brands.Single().Id;

        var result = await service.UpdateAsync(new UpdateBrandDto { Id = id, BrandName = "Sony Corp" });

        Assert.True(result.Succeeded);
        Assert.Equal("Sony Corp", context.Brands.Single().BrandName);
    }

    // ---------- Delete ----------
    [Fact]
    public async Task Delete_BrandWithModels_Fails()
    {
        using var context = TestHelper.CreateContext();
        var brand = new Brand { BrandName = "Apple" };
        context.Brands.Add(brand);
        await context.SaveChangesAsync();
        context.ProductModels.Add(new ProductModel { ModelName = "iPhone 15", Category = "Phone", BrandID = brand.Id });
        await context.SaveChangesAsync();
        var service = new BrandService(TestHelper.CreateUnitOfWork(context));

        var result = await service.DeleteAsync(brand.Id);

        Assert.False(result.Succeeded);
        Assert.False(context.Brands.Single().IsDeleted);
    }

    [Fact]
    public async Task Delete_BrandWithoutModels_SoftDeletes()
    {
        using var context = TestHelper.CreateContext();
        var service = new BrandService(TestHelper.CreateUnitOfWork(context));
        await service.CreateAsync(new CreateBrandDto { BrandName = "Nokia" });
        var id = context.Brands.Single().Id;

        var result = await service.DeleteAsync(id);

        Assert.True(result.Succeeded);
        Assert.True(context.Brands.Single().IsDeleted);
    }
}