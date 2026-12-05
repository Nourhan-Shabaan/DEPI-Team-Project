using BusinessLogic.DTOS.DocumentDtos;
using BusinessLogic.DTOS.ProductDtos;
using BusinessLogic.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using WarrantyOS.ViewModels.DocumentViewModels;
using WarrantyOS.ViewModels.ProductViewModels;
using QRCoder;

namespace WarrantyOS.Controllers
{
    public class ProductsController(IProductService productService,
                                    IProductModelService modelService,
                                    IDocumentService documentService) : Controller
    {
        // مؤقت: لما الشخص الأول يجهز الـ Login هنجيبه من الـ Claims بدل الرقم ده
        private int CurrentUserId => 1;

        #region Index
        public async Task<IActionResult> Index()
        {
            var products = await productService.GetAllAsync(CurrentUserId);
            var model = products.Select(p => new ProductViewModel
            {
                Id = p.Id,
                Name = p.Name,
                SerialNumber = p.SerialNumber,
                PurchaseDate = p.PurchaseDate,
                BrandName = p.BrandName,
                ModelName = p.ModelName
            });
            return View(model);
        }
        #endregion

        #region Details & Passport
        public async Task<IActionResult> Details(int id)
        {
            var model = await BuildDetailsAsync(id);
            if (model is null) return NotFound();
            return View(model);
        }

        public async Task<IActionResult> Passport(int id)
        {
            var model = await BuildDetailsAsync(id);
            if (model is null) return NotFound();
            return View(model);
        }

        private async Task<ProductDetailsViewModel?> BuildDetailsAsync(int id)
        {
            var p = await productService.GetDetailsAsync(id, CurrentUserId);
            if (p is null) return null;

            var docs = await documentService.GetByProductAsync(id, CurrentUserId)
                       ?? Enumerable.Empty<DocumentDto>();

            return new ProductDetailsViewModel
            {
                Id = p.Id,
                Name = p.Name,
                SerialNumber = p.SerialNumber,
                PurchaseDate = p.PurchaseDate,
                BrandName = p.BrandName,
                ModelName = p.ModelName,
                Category = p.Category,
                PublicToken = p.PublicToken,
                DocumentsCount = p.DocumentsCount,
                CreatedOn = p.CreatedOn,
                ModifiedOn = p.ModifiedOn,
                Documents = docs.Select(d => new DocumentViewModel
                {
                    Id = d.Id,
                    DocumentType = d.DocumentType,
                    FileName = d.FileName,
                    UploadedOn = d.UploadedOn
                }).ToList()
            };
        }
        #endregion

        #region Create
        public async Task<IActionResult> Create()
        {
            var model = new ProductFormViewModel();
            await FillModelsAsync(model);
            return View(model);
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(ProductFormViewModel model)
        {
            if (!ModelState.IsValid)
            {
                await FillModelsAsync(model);
                return View(model);
            }

            var result = await productService.CreateAsync(new CreateProductDto
            {
                Name = model.Name,
                SerialNumber = model.SerialNumber,
                PurchaseDate = model.PurchaseDate,
                ProductModelId = model.ProductModelId
            }, CurrentUserId);

            if (!result.Succeeded)
            {
                ModelState.AddModelError(nameof(model.SerialNumber), result.Message!);
                await FillModelsAsync(model);
                return View(model);
            }

            TempData["Success"] = result.Message;
            return RedirectToAction(nameof(Index));
        }
        #endregion

        #region Edit
        public async Task<IActionResult> Edit(int id)
        {
            var dto = await productService.GetForEditAsync(id, CurrentUserId);
            if (dto is null) return NotFound();

            var model = new ProductFormViewModel
            {
                Id = dto.Id,
                Name = dto.Name,
                SerialNumber = dto.SerialNumber,
                PurchaseDate = dto.PurchaseDate,
                ProductModelId = dto.ProductModelId
            };
            await FillModelsAsync(model);
            return View(model);
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(ProductFormViewModel model)
        {
            if (!ModelState.IsValid)
            {
                await FillModelsAsync(model);
                return View(model);
            }

            var result = await productService.UpdateAsync(new UpdateProductDto
            {
                Id = model.Id,
                Name = model.Name,
                SerialNumber = model.SerialNumber,
                PurchaseDate = model.PurchaseDate,
                ProductModelId = model.ProductModelId
            }, CurrentUserId);

            if (!result.Succeeded)
            {
                ModelState.AddModelError(nameof(model.SerialNumber), result.Message!);
                await FillModelsAsync(model);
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
            var result = await productService.DeleteAsync(id, CurrentUserId);
            TempData[result.Succeeded ? "Success" : "Error"] = result.Message;
            return RedirectToAction(nameof(Index));
        }
        #endregion

        #region Helpers
        private async Task FillModelsAsync(ProductFormViewModel model)
        {
            var models = await modelService.GetAllAsync();
            model.ProductModels = models.Select(m => new SelectListItem
            {
                Value = m.Id.ToString(),
                Text = m.ModelName
            });
        }
        #endregion

        #region QR
        // بترجع صورة QR للمالك بس
        public async Task<IActionResult> Qr(int id)
        {
            var p = await productService.GetDetailsAsync(id, CurrentUserId);
            if (p is null || string.IsNullOrEmpty(p.PublicToken)) return NotFound();

            var url = $"{Request.Scheme}://{Request.Host}/public/product/{p.PublicToken}";

            using var generator = new QRCodeGenerator();
            using var data = generator.CreateQrCode(url, QRCodeGenerator.ECCLevel.Q);
            var png = new PngByteQRCode(data).GetGraphic(20);

            return File(png, "image/png");
        }
        #endregion
    }
}