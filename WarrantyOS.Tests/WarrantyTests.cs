using BusinessLogic.DTOS.WarrantyDtos;
using BusinessLogic.Helpers;
using BusinessLogic.Services.Classes;
using DataAccess.Contexts;
using DataAccess.Enums;
using DataAccess.Models;
using Xunit;

namespace WarrantyOS.Tests;

public class WarrantyTests
{
    private static readonly DateTime Start = new(2026, 1, 1);
    private static readonly DateTime End = new(2026, 12, 31);

    // ================= 1) حساب الحالة =================
    [Fact]
    public void Status_BeforeStart_IsNotStarted()
    {
        var status = WarrantyStatusCalculator.Calculate(Start, End, new DateTime(2025, 12, 31));
        Assert.Equal(WarrantyStatus.NotStarted, status);
    }

    [Fact]
    public void Status_OnStartDate_IsActive()
    {
        var status = WarrantyStatusCalculator.Calculate(Start, End, Start);
        Assert.Equal(WarrantyStatus.Active, status);
    }

    [Fact]
    public void Status_Between_IsActive()
    {
        var status = WarrantyStatusCalculator.Calculate(Start, End, new DateTime(2026, 6, 15));
        Assert.Equal(WarrantyStatus.Active, status);
    }

    [Fact]
    public void Status_OnEndDate_IsActive()
    {
        var status = WarrantyStatusCalculator.Calculate(Start, End, End);
        Assert.Equal(WarrantyStatus.Active, status);
    }

    [Fact]
    public void Status_AfterEnd_IsExpired()
    {
        var status = WarrantyStatusCalculator.Calculate(Start, End, new DateTime(2027, 1, 1));
        Assert.Equal(WarrantyStatus.Expired, status);
    }

    // ================= 2) إضافة الضمان =================
    private static async Task<(ApplicationDbContext ctx, WarrantyService service, int productId)> SetupAsync()
    {
        var ctx = TestHelper.CreateContext();
        var brand = new Brand { BrandName = "Samsung" };
        ctx.Brands.Add(brand);
        await ctx.SaveChangesAsync();

        var model = new ProductModel { ModelName = "S24", Category = "Phone", BrandID = brand.Id };
        ctx.ProductModels.Add(model);
        await ctx.SaveChangesAsync();

        var product = new Product { ProductName = "My Phone", SerialNumber = "SN1", ProductModelID = model.Id };
        ctx.Products.Add(product);
        await ctx.SaveChangesAsync();

        return (ctx, new WarrantyService(TestHelper.CreateUnitOfWork(ctx)), product.Id);
    }

    [Fact]
    public async Task Create_ValidWarranty_LinksToProduct()
    {
        var (ctx, service, productId) = await SetupAsync();
        using var _ = ctx;

        var result = await service.CreateAsync(new CreateWarrantyDto
        {
            ProductID = productId,
            StartDate = Start,
            EndDate = End,
            WarrantyType = WarrantyType.Manufacturer
        });

        Assert.True(result.Succeeded);
        Assert.Equal(productId, ctx.Warranties.Single().ProductID);
    }

    [Fact]
    public async Task Create_EndBeforeStart_Fails()
    {
        var (ctx, service, productId) = await SetupAsync();
        using var _ = ctx;

        var result = await service.CreateAsync(new CreateWarrantyDto
        {
            ProductID = productId,
            StartDate = End,
            EndDate = Start,
            WarrantyType = WarrantyType.Manufacturer
        });

        Assert.False(result.Succeeded);
        Assert.Empty(ctx.Warranties);
    }

    [Fact]
    public async Task Create_EndEqualsStart_Fails()
    {
        var (ctx, service, productId) = await SetupAsync();
        using var _ = ctx;

        var result = await service.CreateAsync(new CreateWarrantyDto
        {
            ProductID = productId,
            StartDate = Start,
            EndDate = Start,
            WarrantyType = WarrantyType.Manufacturer
        });

        Assert.False(result.Succeeded);
    }

    [Fact]
    public async Task Create_OverlapSameType_Fails()
    {
        var (ctx, service, productId) = await SetupAsync();
        using var _ = ctx;
        await service.CreateAsync(new CreateWarrantyDto
        {
            ProductID = productId,
            StartDate = Start,
            EndDate = End,
            WarrantyType = WarrantyType.Manufacturer
        });

        var result = await service.CreateAsync(new CreateWarrantyDto
        {
            ProductID = productId,
            StartDate = new DateTime(2026, 6, 1),
            EndDate = new DateTime(2027, 6, 1),
            WarrantyType = WarrantyType.Manufacturer
        });

        Assert.False(result.Succeeded);
        Assert.Single(ctx.Warranties);
    }

    [Fact]
    public async Task Create_OverlapDifferentType_Succeeds()
    {
        var (ctx, service, productId) = await SetupAsync();
        using var _ = ctx;
        await service.CreateAsync(new CreateWarrantyDto
        {
            ProductID = productId,
            StartDate = Start,
            EndDate = End,
            WarrantyType = WarrantyType.Manufacturer
        });

        var result = await service.CreateAsync(new CreateWarrantyDto
        {
            ProductID = productId,
            StartDate = new DateTime(2026, 6, 1),
            EndDate = new DateTime(2027, 6, 1),
            WarrantyType = WarrantyType.Extended
        });

        Assert.True(result.Succeeded);
        Assert.Equal(2, ctx.Warranties.Count());
    }

    // ================= 3) التحقق من صلاحية ضمان المنتج =================
    [Fact]
    public async Task Validate_NoWarranty_IsInvalid()
    {
        var (ctx, service, productId) = await SetupAsync();
        using var _ = ctx;

        var result = await service.ValidateProductWarrantyAsync(productId);

        Assert.False(result.IsValid);
        Assert.Equal("NoWarranty", result.Status);
    }

    [Fact]
    public async Task Validate_ActiveWarranty_IsValid()
    {
        var (ctx, service, productId) = await SetupAsync();
        using var _ = ctx;
        await service.CreateAsync(new CreateWarrantyDto
        {
            ProductID = productId,
            StartDate = DateTime.Today.AddDays(-10),
            EndDate = DateTime.Today.AddDays(100),
            WarrantyType = WarrantyType.Manufacturer
        });

        var result = await service.ValidateProductWarrantyAsync(productId);

        Assert.True(result.IsValid);
        Assert.Equal("Active", result.Status);
    }

    [Fact]
    public async Task Validate_ExpiredWarranty_IsInvalid()
    {
        var (ctx, service, productId) = await SetupAsync();
        using var _ = ctx;
        await service.CreateAsync(new CreateWarrantyDto
        {
            ProductID = productId,
            StartDate = DateTime.Today.AddDays(-200),
            EndDate = DateTime.Today.AddDays(-10),
            WarrantyType = WarrantyType.Manufacturer
        });

        var result = await service.ValidateProductWarrantyAsync(productId);

        Assert.False(result.IsValid);
        Assert.Equal("Expired", result.Status);
    }

    [Fact]
    public async Task Validate_FutureWarranty_IsNotStarted()
    {
        var (ctx, service, productId) = await SetupAsync();
        using var _ = ctx;
        await service.CreateAsync(new CreateWarrantyDto
        {
            ProductID = productId,
            StartDate = DateTime.Today.AddDays(10),
            EndDate = DateTime.Today.AddDays(200),
            WarrantyType = WarrantyType.Manufacturer
        });

        var result = await service.ValidateProductWarrantyAsync(productId);

        Assert.False(result.IsValid);
        Assert.Equal("NotStarted", result.Status);
    }

    [Fact]
    public async Task Validate_ExpiredBasicButActiveExtended_IsValid()
    {
        var (ctx, service, productId) = await SetupAsync();
        using var _ = ctx;
        await service.CreateAsync(new CreateWarrantyDto
        {
            ProductID = productId,
            StartDate = DateTime.Today.AddDays(-400),
            EndDate = DateTime.Today.AddDays(-35),
            WarrantyType = WarrantyType.Manufacturer
        });
        await service.CreateAsync(new CreateWarrantyDto
        {
            ProductID = productId,
            StartDate = DateTime.Today.AddDays(-30),
            EndDate = DateTime.Today.AddDays(300),
            WarrantyType = WarrantyType.Extended
        });

        var result = await service.ValidateProductWarrantyAsync(productId);

        Assert.True(result.IsValid);
    }
}