using BusinessLogic.DTOS.ClaimDtos;
using BusinessLogic.DTOS.WarrantyDtos;
using BusinessLogic.Services.Classes;
using DataAccess.Contexts;
using DataAccess.Enums;
using DataAccess.Models;
using Xunit;

namespace WarrantyOS.Tests;

public class ClaimServiceTests
{
    private record Env(ApplicationDbContext Ctx, ClaimService Claims, WarrantyService Warranties,
                       int ProductId, int UserId, int CenterId);

    // يجهّز: براند + موديل + منتج + مستخدم + مركز صيانة
    private static async Task<Env> SetupAsync()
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

        var user = new User { FullName = "Test Customer", Email = "t@t.com" };
        ctx.Users.Add(user);

        var center = new ServiceCenter { CenterName = "Cairo Center" };
        ctx.ServiceCenters.Add(center);
        await ctx.SaveChangesAsync();

        var uow = TestHelper.CreateUnitOfWork(ctx);
        var warranties = new WarrantyService(uow);
        var claims = new ClaimService(uow, warranties);

        return new Env(ctx, claims, warranties, product.Id, user.UserID, center.ServiceCenterID);
    }

    private static Task AddActiveWarrantyAsync(Env e)
        => e.Warranties.CreateAsync(new CreateWarrantyDto
        {
            ProductID = e.ProductId,
            StartDate = DateTime.Today.AddDays(-10),
            EndDate = DateTime.Today.AddDays(100),
            WarrantyType = WarrantyType.Manufacturer
        });

    private static SubmitClaimDto NewClaim(Env e) => new()
    {
        ProductID = e.ProductId,
        UserID = e.UserId,
        ProblemDescription = "Screen is broken",
        Priority = Priority.High
    };

    // يجهّز طلب جاهز بالحالة المطلوبة
    private static async Task<int> SeedClaimAsync(Env e, ClaimStatus status)
    {
        await AddActiveWarrantyAsync(e);
        await e.Claims.SubmitAsync(NewClaim(e));
        var claim = e.Ctx.WarrantyClaims.Single();
        claim.ClaimStatus = status;
        if (status is ClaimStatus.Assigned or ClaimStatus.InProgress)
            claim.ServiceCenterID = e.CenterId;
        await e.Ctx.SaveChangesAsync();
        return claim.Id;
    }

    // ================= تقديم طلب =================
    [Fact]
    public async Task Submit_WithActiveWarranty_CreatesPendingClaim()
    {
        var e = await SetupAsync();
        using var _ = e.Ctx;
        await AddActiveWarrantyAsync(e);

        var result = await e.Claims.SubmitAsync(NewClaim(e));

        Assert.True(result.Succeeded);
        var claim = e.Ctx.WarrantyClaims.Single();
        Assert.Equal(ClaimStatus.Pending, claim.ClaimStatus);
        Assert.Equal(Priority.High, claim.Priority);
        Assert.Null(claim.ServiceCenterID);
    }

    [Fact]
    public async Task Submit_NoWarranty_Fails()
    {
        var e = await SetupAsync();
        using var _ = e.Ctx;

        var result = await e.Claims.SubmitAsync(NewClaim(e));

        Assert.False(result.Succeeded);
        Assert.Empty(e.Ctx.WarrantyClaims);
    }

    [Fact]
    public async Task Submit_ExpiredWarranty_Fails()
    {
        var e = await SetupAsync();
        using var _ = e.Ctx;
        await e.Warranties.CreateAsync(new CreateWarrantyDto
        {
            ProductID = e.ProductId,
            StartDate = DateTime.Today.AddDays(-200),
            EndDate = DateTime.Today.AddDays(-10),
            WarrantyType = WarrantyType.Manufacturer
        });

        var result = await e.Claims.SubmitAsync(NewClaim(e));

        Assert.False(result.Succeeded);
        Assert.Empty(e.Ctx.WarrantyClaims);
    }

    [Fact]
    public async Task Submit_EmptyDescription_Fails()
    {
        var e = await SetupAsync();
        using var _ = e.Ctx;
        await AddActiveWarrantyAsync(e);
        var dto = NewClaim(e);
        dto.ProblemDescription = "   ";

        var result = await e.Claims.SubmitAsync(dto);

        Assert.False(result.Succeeded);
    }

    [Fact]
    public async Task Submit_SecondOpenClaimSameProduct_Fails()
    {
        var e = await SetupAsync();
        using var _ = e.Ctx;
        await AddActiveWarrantyAsync(e);
        await e.Claims.SubmitAsync(NewClaim(e));

        var result = await e.Claims.SubmitAsync(NewClaim(e));

        Assert.False(result.Succeeded);
        Assert.Single(e.Ctx.WarrantyClaims);
    }

    // ================= قبول ورفض =================
    [Fact]
    public async Task Review_Accept_SetsAccepted()
    {
        var e = await SetupAsync();
        using var _ = e.Ctx;
        var id = await SeedClaimAsync(e, ClaimStatus.Pending);

        var result = await e.Claims.ReviewAsync(new ReviewClaimDto { ClaimId = id, Accept = true });

        Assert.True(result.Succeeded);
        Assert.Equal(ClaimStatus.Accepted, e.Ctx.WarrantyClaims.Single().ClaimStatus);
    }

    [Fact]
    public async Task Review_RejectWithReason_SetsRejected()
    {
        var e = await SetupAsync();
        using var _ = e.Ctx;
        var id = await SeedClaimAsync(e, ClaimStatus.Pending);

        var result = await e.Claims.ReviewAsync(new ReviewClaimDto
        {
            ClaimId = id,
            Accept = false,
            RejectionReason = "Physical damage"
        });

        Assert.True(result.Succeeded);
        var claim = e.Ctx.WarrantyClaims.Single();
        Assert.Equal(ClaimStatus.Rejected, claim.ClaimStatus);
        Assert.Equal("Physical damage", claim.RejectionReason);
    }

    [Fact]
    public async Task Review_RejectWithoutReason_Fails()
    {
        var e = await SetupAsync();
        using var _ = e.Ctx;
        var id = await SeedClaimAsync(e, ClaimStatus.Pending);

        var result = await e.Claims.ReviewAsync(new ReviewClaimDto { ClaimId = id, Accept = false });

        Assert.False(result.Succeeded);
        Assert.Equal(ClaimStatus.Pending, e.Ctx.WarrantyClaims.Single().ClaimStatus);
    }

    [Fact]
    public async Task Review_AlreadyAccepted_Fails()
    {
        var e = await SetupAsync();
        using var _ = e.Ctx;
        var id = await SeedClaimAsync(e, ClaimStatus.Accepted);

        var result = await e.Claims.ReviewAsync(new ReviewClaimDto { ClaimId = id, Accept = true });

        Assert.False(result.Succeeded);
    }

    // ================= تعيين مركز الصيانة =================
    [Fact]
    public async Task Assign_AcceptedClaim_SetsCenterAndAssigned()
    {
        var e = await SetupAsync();
        using var _ = e.Ctx;
        var id = await SeedClaimAsync(e, ClaimStatus.Accepted);

        var result = await e.Claims.AssignServiceCenterAsync(
            new AssignServiceCenterDto { ClaimId = id, ServiceCenterID = e.CenterId });

        Assert.True(result.Succeeded);
        var claim = e.Ctx.WarrantyClaims.Single();
        Assert.Equal(ClaimStatus.Assigned, claim.ClaimStatus);
        Assert.Equal(e.CenterId, claim.ServiceCenterID);
    }

    [Fact]
    public async Task Assign_PendingClaim_Fails()
    {
        var e = await SetupAsync();
        using var _ = e.Ctx;
        var id = await SeedClaimAsync(e, ClaimStatus.Pending);

        var result = await e.Claims.AssignServiceCenterAsync(
            new AssignServiceCenterDto { ClaimId = id, ServiceCenterID = e.CenterId });

        Assert.False(result.Succeeded);
        Assert.Null(e.Ctx.WarrantyClaims.Single().ServiceCenterID);
    }

    [Fact]
    public async Task Assign_RejectedClaim_Fails()
    {
        var e = await SetupAsync();
        using var _ = e.Ctx;
        var id = await SeedClaimAsync(e, ClaimStatus.Rejected);

        var result = await e.Claims.AssignServiceCenterAsync(
            new AssignServiceCenterDto { ClaimId = id, ServiceCenterID = e.CenterId });

        Assert.False(result.Succeeded);
    }

    [Fact]
    public async Task Assign_UnknownCenter_Fails()
    {
        var e = await SetupAsync();
        using var _ = e.Ctx;
        var id = await SeedClaimAsync(e, ClaimStatus.Accepted);

        var result = await e.Claims.AssignServiceCenterAsync(
            new AssignServiceCenterDto { ClaimId = id, ServiceCenterID = 999 });

        Assert.False(result.Succeeded);
    }

    [Fact]
    public async Task Assign_ChangeCenterWhileAssigned_Succeeds()
    {
        var e = await SetupAsync();
        using var _ = e.Ctx;
        var id = await SeedClaimAsync(e, ClaimStatus.Assigned);
        var other = new ServiceCenter { CenterName = "Giza Center" };
        e.Ctx.ServiceCenters.Add(other);
        await e.Ctx.SaveChangesAsync();

        var result = await e.Claims.AssignServiceCenterAsync(
            new AssignServiceCenterDto { ClaimId = id, ServiceCenterID = other.ServiceCenterID });

        Assert.True(result.Succeeded);
        Assert.Equal(other.ServiceCenterID, e.Ctx.WarrantyClaims.Single().ServiceCenterID);
    }

    [Fact]
    public async Task Assign_ChangeCenterWhileInProgress_Fails()
    {
        var e = await SetupAsync();
        using var _ = e.Ctx;
        var id = await SeedClaimAsync(e, ClaimStatus.InProgress);
        var other = new ServiceCenter { CenterName = "Giza Center" };
        e.Ctx.ServiceCenters.Add(other);
        await e.Ctx.SaveChangesAsync();

        var result = await e.Claims.AssignServiceCenterAsync(
            new AssignServiceCenterDto { ClaimId = id, ServiceCenterID = other.ServiceCenterID });

        Assert.False(result.Succeeded);
    }

    // ================= تحديث الحالة =================
    [Fact]
    public async Task UpdateStatus_AssignedToInProgress_Succeeds()
    {
        var e = await SetupAsync();
        using var _ = e.Ctx;
        var id = await SeedClaimAsync(e, ClaimStatus.Assigned);

        var result = await e.Claims.UpdateStatusAsync(id, ClaimStatus.InProgress);

        Assert.True(result.Succeeded);
        Assert.Equal(ClaimStatus.InProgress, e.Ctx.WarrantyClaims.Single().ClaimStatus);
    }

    [Fact]
    public async Task UpdateStatus_InProgressToCompleted_Succeeds()
    {
        var e = await SetupAsync();
        using var _ = e.Ctx;
        var id = await SeedClaimAsync(e, ClaimStatus.InProgress);

        var result = await e.Claims.UpdateStatusAsync(id, ClaimStatus.Completed);

        Assert.True(result.Succeeded);
    }

    [Fact]
    public async Task UpdateStatus_PendingToCompleted_Fails()
    {
        var e = await SetupAsync();
        using var _ = e.Ctx;
        var id = await SeedClaimAsync(e, ClaimStatus.Pending);

        var result = await e.Claims.UpdateStatusAsync(id, ClaimStatus.Completed);

        Assert.False(result.Succeeded);
        Assert.Equal(ClaimStatus.Pending, e.Ctx.WarrantyClaims.Single().ClaimStatus);
    }

    [Fact]
    public async Task UpdateStatus_FromRejected_Fails()
    {
        var e = await SetupAsync();
        using var _ = e.Ctx;
        var id = await SeedClaimAsync(e, ClaimStatus.Rejected);

        var result = await e.Claims.UpdateStatusAsync(id, ClaimStatus.Accepted);

        Assert.False(result.Succeeded);
    }

    [Fact]
    public async Task UpdateStatus_UnknownClaim_Fails()
    {
        var e = await SetupAsync();
        using var _ = e.Ctx;

        var result = await e.Claims.UpdateStatusAsync(999, ClaimStatus.Accepted);

        Assert.False(result.Succeeded);
    }
}