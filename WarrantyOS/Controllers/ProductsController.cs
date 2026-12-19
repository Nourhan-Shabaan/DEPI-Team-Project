using BusinessLogic.DTOS.DocumentDtos;
using BusinessLogic.DTOS.ProductDtos;
using BusinessLogic.Services.Interfaces;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using WarrantyOS.Helpers;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using WarrantyOS.ViewModels.DocumentViewModels;
using WarrantyOS.ViewModels.ProductViewModels;
using QRCoder;

namespace WarrantyOS.Controllers
{
    [Authorize]
    public class ProductsController(IProductService productService,
                                    IProductModelService modelService,
                                    IDocumentService documentService,
                                    IWarrantyService warrantyService,
                                    IWebHostEnvironment env) : Controller
    {
        // مؤقت: لما الشخص الأول يجهز الـ Login هنجيبه من الـ Claims بدل الرقم ده
        private int CurrentUserId => int.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out var id) ? id : 0;

        #region Index
        public async Task<IActionResult> Index()
        {
            var products = (await productService.GetAllAsync(CurrentUserId)).ToList();
            var coverage = await GetCoverageAsync(products.Select(p => p.Id));
            var model = products.Select(p =>
            {
                coverage.TryGetValue(p.Id, out var c);
                return new ProductViewModel
                {
                    Id = p.Id,
                    Name = p.Name,
                    SerialNumber = p.SerialNumber,
                    PurchaseDate = p.PurchaseDate,
                    BrandName = p.BrandName,
                    ModelName = p.ModelName,
                    ImageUrl = ProductImageHelper.GetUrl(env.WebRootPath, p.Id),
                    CoverageEnd = c.End,
                    CoverageState = c.State ?? "None"
                };
            }).ToList();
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
                ImageUrl = ProductImageHelper.GetUrl(env.WebRootPath, p.Id),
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
            await ValidateImageAsync(model);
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

            // الـ Service مش بترجّع Id، فبنجيب المنتج الجديد بالسيريال عشان نربط الصورة بيه
            if (model.ImageFile is { Length: > 0 })
            {
                var serial = model.SerialNumber.Trim();
                var created = (await productService.GetAllAsync(CurrentUserId))
                    .FirstOrDefault(p => p.SerialNumber == serial);
                if (created is not null)
                    await ProductImageHelper.SaveAsync(env.WebRootPath, created.Id, model.ImageFile);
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
                ProductModelId = dto.ProductModelId,
                ImageUrl = ProductImageHelper.GetUrl(env.WebRootPath, dto.Id)
            };
            await FillModelsAsync(model);
            return View(model);
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(ProductFormViewModel model)
        {
            await ValidateImageAsync(model);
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
                model.ImageUrl = ProductImageHelper.GetUrl(env.WebRootPath, model.Id);
                await FillModelsAsync(model);
                return View(model);
            }

            if (model.ImageFile is { Length: > 0 })
                await ProductImageHelper.SaveAsync(env.WebRootPath, model.Id, model.ImageFile);
            else if (model.RemoveImage)
                ProductImageHelper.Delete(env.WebRootPath, model.Id);

            TempData["Success"] = result.Message;
            return RedirectToAction(nameof(Index));
        }
        #endregion

        #region Product Image
        // رفع / تغيير صورة المنتج من كارت صفحة Products
        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> UploadImage(int id, IFormFile? image)
        {
            if (await productService.GetDetailsAsync(id, CurrentUserId) is null) return NotFound();

            if (image is null || image.Length == 0)
            {
                TempData["Error"] = "Please choose an image.";
                return RedirectToAction(nameof(Index));
            }

            var error = await ProductImageHelper.SaveAsync(env.WebRootPath, id, image);
            if (error is null) TempData["Success"] = "Product image updated.";
            else TempData["Error"] = error;
            return RedirectToAction(nameof(Index));
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> RemoveImage(int id)
        {
            if (await productService.GetDetailsAsync(id, CurrentUserId) is null) return NotFound();
            ProductImageHelper.Delete(env.WebRootPath, id);
            TempData["Success"] = "Product image removed.";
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
        private async Task ValidateImageAsync(ProductFormViewModel model)
        {
            var error = await ProductImageHelper.ValidateAsync(model.ImageFile);
            if (error is not null) ModelState.AddModelError(nameof(model.ImageFile), error);
        }

        // آخر ضمان لكل منتج (قراءة فقط من الـ Warranty service) عشان كروت Products
        private async Task<Dictionary<int, (DateTime? End, string? State)>> GetCoverageAsync(IEnumerable<int> productIds)
        {
            var result = new Dictionary<int, (DateTime?, string?)>();
            var ids = productIds.ToHashSet();
            if (ids.Count == 0) return result;

            var today = DateTime.Today;
            var warranties = (await warrantyService.GetAllAsync()).Where(w => ids.Contains(w.ProductID));
            foreach (var group in warranties.GroupBy(w => w.ProductID))
            {
                var w = group.OrderByDescending(x => x.EndDate).First();
                string state;
                if (w.EndDate.Date < today) state = "Expired";
                else if (w.StartDate.Date > today) state = "Upcoming";
                else if ((w.EndDate.Date - today).TotalDays <= 60) state = "Expiring";
                else state = "Active";
                result[group.Key] = (w.EndDate, state);
            }
            return result;
        }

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
        // صفحة QR Code: اختيار منتج وعرض الكود + تحميل / طباعة / مشاركة
        public async Task<IActionResult> QrCode(int? id)
        {
            var products = (await productService.GetAllAsync(CurrentUserId)).ToList();
            var model = new QrCodePageViewModel
            {
                Products = products.Select(p => new ProductViewModel
                {
                    Id = p.Id,
                    Name = p.Name,
                    SerialNumber = p.SerialNumber,
                    BrandName = p.BrandName,
                    ModelName = p.ModelName
                }).ToList()
            };

            if (products.Count == 0) return View(model);

            var p = await productService.GetDetailsAsync(id ?? products[0].Id, CurrentUserId);
            if (p is null) return NotFound();

            var url = string.IsNullOrEmpty(p.PublicToken)
                ? string.Empty
                : $"{Request.Scheme}://{Request.Host}/public/product/{p.PublicToken}";
            var brandCode = new string(p.BrandName.Where(char.IsLetterOrDigit).Take(4).ToArray()).ToUpperInvariant();

            model.SelectedId = p.Id;
            model.Name = p.Name;
            model.BrandName = p.BrandName;
            model.ModelName = p.ModelName;
            model.Category = p.Category;
            model.SerialNumber = p.SerialNumber;
            model.PublicToken = p.PublicToken;
            model.PublicUrl = url;
            model.Checksum = url.Length == 0
                ? "-"
                : "0x" + Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(url)))[..8];
            model.PassportCode = $"#DPP-{p.Id:0000}-{brandCode}";
            model.ImageUrl = ProductImageHelper.GetUrl(env.WebRootPath, p.Id);
            model.RegisteredOn = p.CreatedOn;
            return View(model);
        }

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