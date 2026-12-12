using BusinessLogic.Services.Classes;
using BusinessLogic.Services.Interfaces;
using DataAccess.Contexts;
using DataAccess.Enums;
using DataAccess.Models;
using BusinessLogic.DTOS.WarrantyDtos;
using Microsoft.AspNetCore.Mvc;
using WarrantyOS.Controllers;
using WarrantyOS.ViewModels.ClaimViewModels;
using Xunit;

namespace WarrantyOS.Tests;

public class PermissionTests
{
    private class FakeUser(int? id, bool isAdmin) : ICurrentUser
    {
        public int? UserId => id;
        public bool IsAdmin => isAdmin;
    }

    private record Env(ApplicationDbContext Ctx, ClaimService Service, int ProductId, int OwnerId, int OtherId, int ClaimId);

    // يجهّز: منتج بضمان ساري + عميلين + طلب واحد بتاع العميل الأول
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
        var owner = new User { FullName = "Owner", Email = "o@t.com" };
        var other = new User { FullName = "Other", Email = "x@t.com" };
        ctx.Users.AddRange(owner, other);
        await ctx.SaveChangesAsync();

        var uow = TestHelper.CreateUnitOfWork(ctx);
        var warranties = new WarrantyService(uow);
        await warranties.CreateAsync(new CreateWarrantyDto
        {
            ProductID = product.Id,
            StartDate = DateTime.Today.AddDays(-10),
            EndDate = DateTime.Today.AddDays(100),
            WarrantyType = WarrantyType.Manufacturer
        });

        var service = new ClaimService(uow, warranties);
        await service.SubmitAsync(new BusinessLogic.DTOS.ClaimDtos.SubmitClaimDto
        {
            ProductID = product.Id,
            UserID = owner.UserID,
            ProblemDescription = "Broken",
            Priority = Priority.High
        });

        return new Env(ctx, service, product.Id, owner.UserID, other.UserID, ctx.WarrantyClaims.Single().Id);
    }

    private static ClaimsController Controller(Env e, ICurrentUser user) => new(e.Service, user);

    // ---------- Index ----------
    [Fact]
    public async Task Index_Admin_SeesAllClaims()
    {
        var e = await SetupAsync(); using var _ = e.Ctx;
        var result = await Controller(e, new FakeUser(e.OtherId, true)).Index();

        var model = Assert.IsAssignableFrom<IEnumerable<ClaimViewModel>>(Assert.IsType<ViewResult>(result).Model);
        Assert.Single(model);
    }

    [Fact]
    public async Task Index_Customer_SeesOnlyOwnClaims()
    {
        var e = await SetupAsync(); using var _ = e.Ctx;
        var result = await Controller(e, new FakeUser(e.OtherId, false)).Index();

        var model = Assert.IsAssignableFrom<IEnumerable<ClaimViewModel>>(Assert.IsType<ViewResult>(result).Model);
        Assert.Empty(model);
    }

    [Fact]
    public async Task Index_Customer_SeesOwnClaim()
    {
        var e = await SetupAsync(); using var _ = e.Ctx;
        var result = await Controller(e, new FakeUser(e.OwnerId, false)).Index();

        var model = Assert.IsAssignableFrom<IEnumerable<ClaimViewModel>>(Assert.IsType<ViewResult>(result).Model);
        Assert.Single(model);
    }

    // ---------- Details ----------
    [Fact]
    public async Task Details_Owner_CanView()
    {
        var e = await SetupAsync(); using var _ = e.Ctx;
        var result = await Controller(e, new FakeUser(e.OwnerId, false)).Details(e.ClaimId);
        Assert.IsType<ViewResult>(result);
    }

    [Fact]
    public async Task Details_OtherCustomer_IsForbidden()
    {
        var e = await SetupAsync(); using var _ = e.Ctx;
        var result = await Controller(e, new FakeUser(e.OtherId, false)).Details(e.ClaimId);
        Assert.IsType<ForbidResult>(result);
    }

    [Fact]
    public async Task Details_Admin_CanViewAnyClaim()
    {
        var e = await SetupAsync(); using var _ = e.Ctx;
        var result = await Controller(e, new FakeUser(e.OtherId, true)).Details(e.ClaimId);
        Assert.IsType<ViewResult>(result);
    }

    // ---------- Admin-only actions ----------
    [Fact]
    public async Task Review_Customer_IsForbidden()
    {
        var e = await SetupAsync(); using var _ = e.Ctx;
        var result = await Controller(e, new FakeUser(e.OwnerId, false)).Review(e.ClaimId);
        Assert.IsType<ForbidResult>(result);
    }

    [Fact]
    public async Task Review_Admin_CanOpen()
    {
        var e = await SetupAsync(); using var _ = e.Ctx;
        var result = await Controller(e, new FakeUser(e.OtherId, true)).Review(e.ClaimId);
        Assert.IsType<ViewResult>(result);
    }

    [Fact]
    public async Task Accept_Customer_IsForbiddenAndClaimStaysPending()
    {
        var e = await SetupAsync(); using var _ = e.Ctx;
        var result = await Controller(e, new FakeUser(e.OwnerId, false)).Accept(e.ClaimId);

        Assert.IsType<ForbidResult>(result);
        Assert.Equal(ClaimStatus.Pending, e.Ctx.WarrantyClaims.Single().ClaimStatus);
    }

    [Fact]
    public async Task Reject_Customer_IsForbidden()
    {
        var e = await SetupAsync(); using var _ = e.Ctx;
        var result = await Controller(e, new FakeUser(e.OwnerId, false))
            .Reject(new ReviewClaimViewModel { ClaimId = e.ClaimId, RejectionReason = "x" });

        Assert.IsType<ForbidResult>(result);
        Assert.Equal(ClaimStatus.Pending, e.Ctx.WarrantyClaims.Single().ClaimStatus);
    }

    [Fact]
    public async Task Assign_Customer_IsForbidden()
    {
        var e = await SetupAsync(); using var _ = e.Ctx;
        var result = await Controller(e, new FakeUser(e.OwnerId, false)).Assign(e.ClaimId);
        Assert.IsType<ForbidResult>(result);
    }
}