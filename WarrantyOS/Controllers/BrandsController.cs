using BusinessLogic.DTOS.BrandDtos;
using BusinessLogic.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WarrantyOS.ViewModels.BrandViewModels;
namespace Presentation.Controllers;
[Authorize]
public class BrandsController(IBrandService brandService) : Controller
{

    #region Index
    public async Task<IActionResult> Index()
    {
        var brands = await brandService.GetAllAsync();
        var model = brands.Select(b => new BrandViewModel
        {
            Id = b.Id,
            BrandName = b.BrandName,
            Description = b.Description,
            ModelsCount = b.ModelsCount
        });
        return View(model);
    }
    #endregion

    #region Details
    public async Task<IActionResult> Details(int id)
    {
        var brand = await brandService.GetDetailsAsync(id);
        if (brand is null) return NotFound();

        var model = new BrandDetailsViewModel
        {
            Id = brand.Id,
            BrandName = brand.BrandName,
            Description = brand.Description,
            CreatedOn = brand.CreatedOn,
            ModifiedOn = brand.ModifiedOn,
            ProductModels = brand.ProductModels.Select(m => new ModelItemViewModel
            {
                Id = m.Id,
                ModelName = m.ModelName,
                Category = m.Category
            }).ToList()
        };
        return View(model);
    }
    #endregion

    #region Create
    public IActionResult Create() => View(new BrandFormViewModel());


    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(BrandFormViewModel model)
    {
        if (!ModelState.IsValid) return View(model);

        var result = await brandService.CreateAsync(new CreateBrandDto
        {
            BrandName = model.BrandName,
            Description = model.Description
        });

        if (!result.Succeeded)
        {
            ModelState.AddModelError(nameof(model.BrandName), result.Message!);
            return View(model);
        }

        TempData["Success"] = result.Message;
        return RedirectToAction(nameof(Index));
    }

    #endregion

    #region Edit

    public async Task<IActionResult> Edit(int id)
    {
        var dto = await brandService.GetForEditAsync(id);
        if (dto is null) return NotFound();

        return View(new BrandFormViewModel
        {
            Id = dto.Id,
            BrandName = dto.BrandName,
            Description = dto.Description
        });
    }


    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(BrandFormViewModel model)
    {
        if (!ModelState.IsValid) return View(model);

        var result = await brandService.UpdateAsync(new UpdateBrandDto
        {
            Id = model.Id,
            BrandName = model.BrandName,
            Description = model.Description
        });

        if (!result.Succeeded)
        {
            ModelState.AddModelError(nameof(model.BrandName), result.Message!);
            return View(model);
        }

        TempData["Success"] = result.Message;
        return RedirectToAction(nameof(Index));
    }
    #endregion

    #region Delete
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        var result = await brandService.DeleteAsync(id);
        TempData[result.Succeeded ? "Success" : "Error"] = result.Message;
        return RedirectToAction(nameof(Index));
    } 
    #endregion

}