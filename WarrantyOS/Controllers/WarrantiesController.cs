using BusinessLogic.DTOS.WarrantyDtos;
using BusinessLogic.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using WarrantyOS.ViewModels.WarrantyViewModels;

namespace Presentation.Controllers;

[Authorize]
public class WarrantiesController(IWarrantyService service) : Controller
{
    public async Task<IActionResult> Index()
    {
        var items = await service.GetAllAsync();
        return View(items.Select(ToViewModel));
    }

    public async Task<IActionResult> Details(int id)
    {
        var dto = await service.GetDetailsAsync(id);
        if (dto is null) return NotFound();
        return View(ToViewModel(dto));
    }

    // GET: Create
    public async Task<IActionResult> Create()
    {
        var model = new WarrantyFormViewModel();
        await FillProductsAsync(model);
        return View(model);
    }

    // POST: Create
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(WarrantyFormViewModel model)
    {
        if (!ModelState.IsValid)
        {
            await FillProductsAsync(model);
            return View(model);
        }

        var result = await service.CreateAsync(new CreateWarrantyDto
        {
            ProductID = model.ProductID,
            StartDate = model.StartDate,
            EndDate = model.EndDate,
            WarrantyType = model.WarrantyType,
            Terms = model.Terms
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

    // GET: Edit
    public async Task<IActionResult> Edit(int id)
    {
        var dto = await service.GetForEditAsync(id);
        if (dto is null) return NotFound();

        var model = new WarrantyFormViewModel
        {
            Id = dto.Id,
            ProductID = dto.ProductID,
            StartDate = dto.StartDate,
            EndDate = dto.EndDate,
            WarrantyType = dto.WarrantyType,
            Terms = dto.Terms
        };
        await FillProductsAsync(model);
        return View(model);
    }

    // POST: Edit
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(WarrantyFormViewModel model)
    {
        if (!ModelState.IsValid)
        {
            await FillProductsAsync(model);
            return View(model);
        }

        var result = await service.UpdateAsync(new UpdateWarrantyDto
        {
            Id = model.Id,
            ProductID = model.ProductID,
            StartDate = model.StartDate,
            EndDate = model.EndDate,
            WarrantyType = model.WarrantyType,
            Terms = model.Terms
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

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        var result = await service.DeleteAsync(id);
        TempData[result.Succeeded ? "Success" : "Error"] = result.Message;
        return RedirectToAction(nameof(Index));
    }

    // ---------- Helpers ----------
    private async Task FillProductsAsync(WarrantyFormViewModel model)
    {
        var products = await service.GetProductOptionsAsync();
        model.Products = products.Select(p => new SelectListItem
        {
            Value = p.Id.ToString(),
            Text = p.DisplayName,
            Selected = p.Id == model.ProductID
        });
    }

    private static WarrantyViewModel ToViewModel(WarrantyDto d) => new()
    {
        Id = d.Id,
        ProductID = d.ProductID,
        ProductName = d.ProductName,
        SerialNumber = d.SerialNumber,
        BrandName = d.BrandName,
        ModelName = d.ModelName,
        ImagePath = d.ImagePath,
        StartDate = d.StartDate,
        EndDate = d.EndDate,
        WarrantyType = d.WarrantyType,
        Terms = d.Terms,
        WarrantyStatus = d.WarrantyStatus,
        DaysRemaining = d.DaysRemaining,
        CreatedOn = d.CreatedOn,
        ModifiedOn = d.ModifiedOn
    };
}