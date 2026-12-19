using BusinessLogic.DTOS.ProductModelDtos;
using BusinessLogic.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using WarrantyOS.ViewModels.ProductModelViewModels;
namespace WarrantyOS.Controllers
{
    [Authorize]
    public class ProductModelsController(IProductModelService service) : Controller
    {
       
        #region Index
        public async Task<IActionResult> Index()
        {
            var models = await service.GetAllAsync();
            return View(models.Select(ToViewModel));
        }
        #endregion

        #region Details
        public async Task<IActionResult> Details(int id)
        {
            var dto = await service.GetDetailsAsync(id);
            if (dto is null) return NotFound();

            return View(ToViewModel(dto));
        }
        #endregion

        #region Create
        // GET
        public async Task<IActionResult> Create()
        {
            var model = new ProductModelFormViewModel();
            await FillBrandsAsync(model);
            return View(model);
        }

        // POST
        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(ProductModelFormViewModel model)
        {
            if (!ModelState.IsValid)
            {
                await FillBrandsAsync(model);
                return View(model);
            }

            var result = await service.CreateAsync(new CreateProductModelDto
            {
                ModelName = model.ModelName,
                Category = model.Category,
                Description = model.Description,
                BrandID = model.BrandID
            });

            if (!result.Succeeded)
            {
                ModelState.AddModelError(nameof(model.ModelName), result.Message!);
                await FillBrandsAsync(model);
                return View(model);
            }

            TempData["Success"] = result.Message;
            return RedirectToAction(nameof(Index));
        }
        #endregion

        #region Edit
        public async Task<IActionResult> Edit(int id)
        {
            var dto = await service.GetForEditAsync(id);
            if (dto is null) return NotFound();

            var model = new ProductModelFormViewModel
            {
                Id = dto.Id,
                ModelName = dto.ModelName,
                Category = dto.Category,
                Description = dto.Description,
                BrandID = dto.BrandID
            };
            await FillBrandsAsync(model);
            return View(model);
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(ProductModelFormViewModel model)
        {
            if (!ModelState.IsValid)
            {
                await FillBrandsAsync(model);
                return View(model);
            }

            var result = await service.UpdateAsync(new UpdateProductModelDto
            {
                Id = model.Id,
                ModelName = model.ModelName,
                Category = model.Category,
                Description = model.Description,
                BrandID = model.BrandID
            });

            if (!result.Succeeded)
            {
                ModelState.AddModelError(nameof(model.ModelName), result.Message!);
                await FillBrandsAsync(model);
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
            var result = await service.DeleteAsync(id);
            TempData[result.Succeeded ? "Success" : "Error"] = result.Message;
            return RedirectToAction(nameof(Index));
        } 
        #endregion

        #region Helpers 
        private async Task FillBrandsAsync(ProductModelFormViewModel model)
        {
            var brands = await service.GetBrandOptionsAsync();
            model.Brands = brands.Select(b => new SelectListItem
            {
                Value = b.Id.ToString(),
                Text = b.BrandName,
                Selected = b.Id == model.BrandID
            });
        }

        private static ProductModelViewModel ToViewModel(ProductModelDto dto) => new()
        {
            Id = dto.Id,
            ModelName = dto.ModelName,
            Category = dto.Category,
            Description = dto.Description,
            BrandID = dto.BrandID,
            BrandName = dto.BrandName,
            CreatedOn = dto.CreatedOn,
            ModifiedOn = dto.ModifiedOn
        }; 
        #endregion
    }
}
