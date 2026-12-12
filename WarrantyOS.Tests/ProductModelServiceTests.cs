using BusinessLogic.DTOS.ProductModelDtos;
using BusinessLogic.Services.Classes;
using DataAccess.Models;
using Xunit;

namespace WarrantyOS.Tests;

public class ProductModelServiceTests
{
    // يجهّز براند جاهز ويرجّع الـ Id بتاعه
    private static async Task<int> SeedBrandAsync(DataAccess.Contexts.ApplicationDbContext context, string name = "Samsung")
    {
        var brand = new Brand { BrandName = name };
        context.Brands.Add(brand);
        await context.SaveChangesAsync();
        return brand.Id;
    }

    // ---------- Create ----------
    [Fact]
    public async Task Create_ValidModel_Succeeds()
    {
        using var context = TestHelper.CreateContext();
        var brandId = await SeedBrandAsync(context);
        var service = new ProductModelService(TestHelper.CreateUnitOfWork(context));

        var result = await service.CreateAsync(new CreateProductModelDto
        {
            ModelName = "Galaxy S24",
            Category = "Phone",
            BrandID = brandId
        });

        Assert.True(result.Succeeded);
        Assert.Single(context.ProductModels);
    }

    [Fact]
    public async Task Create_BrandNotFound_Fails()
    {
        using var context = TestHelper.CreateContext();
        var service = new ProductModelService(TestHelper.CreateUnitOfWork(context));

        var result = await service.CreateAsync(new CreateProductModelDto
        {
            ModelName = "Ghost",
            Category = "Phone",
            BrandID = 999
        });

        Assert.False(result.Succeeded);
        Assert.Empty(context.ProductModels);
    }

    [Fact]
    public async Task Create_DuplicateNameSameBrand_Fails()
    {
        using var context = TestHelper.CreateContext();
        var brandId = await SeedBrandAsync(context);
        var service = new ProductModelService(TestHelper.CreateUnitOfWork(context));
        await service.CreateAsync(new CreateProductModelDto { ModelName = "S24", Category = "Phone", BrandID = brandId });

        var result = await service.CreateAsync(new CreateProductModelDto { ModelName = "s24", Category = "Phone", BrandID = brandId });

        Assert.False(result.Succeeded);
        Assert.Single(context.ProductModels);
    }

    [Fact]
    public async Task Create_SameNameDifferentBrand_Succeeds()
    {
        using var context = TestHelper.CreateContext();
        var samsung = await SeedBrandAsync(context, "Samsung");
        var apple = await SeedBrandAsync(context, "Apple");
        var service = new ProductModelService(TestHelper.CreateUnitOfWork(context));
        await service.CreateAsync(new CreateProductModelDto { ModelName = "Pro", Category = "Phone", BrandID = samsung });

        var result = await service.CreateAsync(new CreateProductModelDto { ModelName = "Pro", Category = "Phone", BrandID = apple });

        Assert.True(result.Succeeded);
        Assert.Equal(2, context.ProductModels.Count());
    }

    // ---------- Update ----------
    [Fact]
    public async Task Update_ChangesFields()
    {
        using var context = TestHelper.CreateContext();
        var brandId = await SeedBrandAsync(context);
        var service = new ProductModelService(TestHelper.CreateUnitOfWork(context));
        await service.CreateAsync(new CreateProductModelDto { ModelName = "A1", Category = "Phone", BrandID = brandId });
        var id = context.ProductModels.Single().Id;

        var result = await service.UpdateAsync(new UpdateProductModelDto
        {
            Id = id,
            ModelName = "A2",
            Category = "Tablet",
            BrandID = brandId
        });

        Assert.True(result.Succeeded);
        var saved = context.ProductModels.Single();
        Assert.Equal("A2", saved.ModelName);
        Assert.Equal("Tablet", saved.Category);
    }

    // ---------- Delete ----------
    [Fact]
    public async Task Delete_ModelWithoutProducts_SoftDeletes()
    {
        using var context = TestHelper.CreateContext();
        var brandId = await SeedBrandAsync(context);
        var service = new ProductModelService(TestHelper.CreateUnitOfWork(context));
        await service.CreateAsync(new CreateProductModelDto { ModelName = "Old", Category = "Phone", BrandID = brandId });
        var id = context.ProductModels.Single().Id;

        var result = await service.DeleteAsync(id);

        Assert.True(result.Succeeded);
        Assert.True(context.ProductModels.Single().IsDeleted);
    }

    [Fact]
    public async Task Delete_ModelWithProducts_Fails()
    {
        using var context = TestHelper.CreateContext();
        var brandId = await SeedBrandAsync(context);
        var model = new ProductModel { ModelName = "S24", Category = "Phone", BrandID = brandId };
        context.ProductModels.Add(model);
        await context.SaveChangesAsync();
        context.Products.Add(new Product { ProductName = "My Phone", SerialNumber = "SN1", ProductModelID = model.Id });
        await context.SaveChangesAsync();
        var service = new ProductModelService(TestHelper.CreateUnitOfWork(context));

        var result = await service.DeleteAsync(model.Id);

        Assert.False(result.Succeeded);
        Assert.False(context.ProductModels.Single().IsDeleted);
    }
}