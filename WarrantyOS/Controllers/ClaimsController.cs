using BusinessLogic.DTOS.ClaimDtos;
using BusinessLogic.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using WarrantyOS.ViewModels.ClaimViewModels;

namespace WarrantyOS.Controllers;

public class ClaimsController(IClaimService service, ICurrentUser currentUser) : Controller
{
    #region Index
    public async Task<IActionResult> Index()
    {
        var claims = currentUser.IsAdmin
            ? await service.GetAllAsync()
            : await service.GetByUserAsync(currentUser.UserId!.Value);
        return View(claims.Select(ToViewModel));
    }
    #endregion

    #region Details
    public async Task<IActionResult> Details(int id)
    {
        var dto = await service.GetDetailsAsync(id);
        if (dto is null) return NotFound();
        if (!currentUser.IsAdmin && dto.UserID != currentUser.UserId) return Forbid();
        return View(ToViewModel(dto));
    }
    #endregion

    #region Submit
    public async Task<IActionResult> Submit()
    {
        var model = new SubmitClaimViewModel();
        await FillProductsAsync(model); //pre Dro List
        return View(model);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Submit(SubmitClaimViewModel model)
    {
        if (!ModelState.IsValid)
        {
            await FillProductsAsync(model);
            return View(model);
        }

        var result = await service.SubmitAsync(new SubmitClaimDto
        {
            ProductID = model.ProductID,
            UserID = currentUser.UserId!.Value,
            ProblemDescription = model.ProblemDescription,
            Priority = model.Priority
        });

        if (!result.Succeeded)
        {
            ModelState.AddModelError(string.Empty, result.Message!);
            await FillProductsAsync(model);
            return View(model);
        }

        TempData["Success"] = result.Message;
        return RedirectToAction(nameof(Index));
    }
    #endregion

    #region CheckWarranty
    [HttpGet]
    public async Task<IActionResult> CheckWarranty(int productId)
    {
        var result = await service.CheckWarrantyAsync(productId);
        return Json(new { isValid = result.IsValid, status = result.Status, message = result.Message });
    }
    #endregion

    #region Review
    public async Task<IActionResult> Review(int id)
    {
        if (!currentUser.IsAdmin) return Forbid();

        var dto = await service.GetDetailsAsync(id);
        if (dto is null) return NotFound();

        return View(new ReviewClaimViewModel { ClaimId = id, Claim = ToViewModel(dto) });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Accept(int claimId)
    {
        if (!currentUser.IsAdmin) return Forbid();

        var result = await service.ReviewAsync(new ReviewClaimDto { ClaimId = claimId, Accept = true });
        TempData[result.Succeeded ? "Success" : "Error"] = result.Message;
        return RedirectToAction(nameof(Details), new { id = claimId });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Reject(ReviewClaimViewModel model)
    {
        if (!currentUser.IsAdmin) return Forbid();

        var result = await service.ReviewAsync(new ReviewClaimDto
        {
            ClaimId = model.ClaimId,
            Accept = false,
            RejectionReason = model.RejectionReason
        });

        if (!result.Succeeded)
        {
            TempData["Error"] = result.Message;
            return RedirectToAction(nameof(Review), new { id = model.ClaimId });
        }

        TempData["Success"] = result.Message;
        return RedirectToAction(nameof(Details), new { id = model.ClaimId });
    }

    #endregion

    #region Assign Service Center
    public async Task<IActionResult> Assign(int id)
    {
        if (!currentUser.IsAdmin) return Forbid();

        var dto = await service.GetDetailsAsync(id);
        if (dto is null) return NotFound();

        var model = new AssignServiceCenterViewModel
        {
            ClaimId = id,
            Claim = ToViewModel(dto),
            ServiceCenterID = dto.ServiceCenterID ?? 0
        };
        await FillServiceCentersAsync(model);
        return View(model);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Assign(AssignServiceCenterViewModel model)
    {
        if (!currentUser.IsAdmin) return Forbid();

        if (!ModelState.IsValid)
        {
            await ReloadAssignAsync(model);
            return View(model);
        }

        var result = await service.AssignServiceCenterAsync(new AssignServiceCenterDto
        {
            ClaimId = model.ClaimId,
            ServiceCenterID = model.ServiceCenterID
        });

        if (!result.Succeeded)
        {
            ModelState.AddModelError(string.Empty, result.Message!);
            await ReloadAssignAsync(model);
            return View(model);
        }

        TempData["Success"] = result.Message;
        return RedirectToAction(nameof(Details), new { id = model.ClaimId });
    }
    #endregion

    #region Helpers
    private async Task FillProductsAsync(SubmitClaimViewModel model)
    {
        var products = await service.GetProductOptionsAsync();
        model.Products = products.Select(p => new SelectListItem
        {
            Value = p.Id.ToString(),
            Text = p.DisplayName,
            Selected = p.Id == model.ProductID
        });
    }

    private async Task FillServiceCentersAsync(AssignServiceCenterViewModel model)
    {
        var centers = await service.GetServiceCenterOptionsAsync();
        model.ServiceCenters = centers.Select(c => new SelectListItem
        {
            Value = c.Id.ToString(),
            Text = c.Name,
            Selected = c.Id == model.ServiceCenterID
        });
    }

    private async Task ReloadAssignAsync(AssignServiceCenterViewModel model)
    {
        var dto = await service.GetDetailsAsync(model.ClaimId);
        if (dto is not null) model.Claim = ToViewModel(dto);
        await FillServiceCentersAsync(model);
    }

    private static ClaimViewModel ToViewModel(ClaimDto d) => new()
    {
        Id = d.Id,
        SubmissionDate = d.SubmissionDate,
        ProblemDescription = d.ProblemDescription,
        ClaimStatus = d.ClaimStatus,
        Priority = d.Priority,
        RejectionReason = d.RejectionReason,
        ProductID = d.ProductID,
        ProductName = d.ProductName,
        SerialNumber = d.SerialNumber,
        BrandName = d.BrandName,
        ModelName = d.ModelName,
        ImagePath = d.ImagePath,
        UserID = d.UserID,
        UserName = d.UserName,
        ServiceCenterID = d.ServiceCenterID,
        ServiceCenterName = d.ServiceCenterName,
        CreatedOn = d.CreatedOn,
        ModifiedOn = d.ModifiedOn
    };
    #endregion
}