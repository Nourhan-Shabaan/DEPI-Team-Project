using BusinessLogic.DTOS.DocumentDtos;
using BusinessLogic.Services.Interfaces;
using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using WarrantyOS.ViewModels.DocumentViewModels;

namespace WarrantyOS.Controllers
{
    [Authorize]
    public class DocumentsController(IDocumentService documentService, IProductService productService) : Controller
    {
        // مؤقت: هيتبدل بالمستخدم الحقيقي لما الـ Login يجهز
        private int CurrentUserId => int.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out var id) ? id : 0;

        #region Index (Documents page)
        // صفحة Documents: كل مستندات المستخدم من كل منتجاته في مكان واحد
        public async Task<IActionResult> Index()
        {
            var products = (await productService.GetAllAsync(CurrentUserId)).ToList();
            var rows = new List<DocumentRowViewModel>();

            foreach (var p in products)
            {
                var docs = await documentService.GetByProductAsync(p.Id, CurrentUserId);
                if (docs is null) continue;
                rows.AddRange(docs.Select(d => new DocumentRowViewModel
                {
                    Id = d.Id,
                    ProductId = p.Id,
                    ProductName = p.Name,
                    DocumentType = d.DocumentType,
                    FileName = d.FileName,
                    UploadedOn = d.UploadedOn
                }));
            }

            rows = rows.OrderByDescending(r => r.UploadedOn).ToList();
            return View(new DocumentsPageViewModel
            {
                Products = products.Select(p => new SelectListItem
                {
                    Value = p.Id.ToString(),
                    Text = $"{p.Name} ({p.SerialNumber})"
                }).ToList(),
                Certificates = rows.Where(r => r.DocumentType == "WarrantyCertificate").ToList(),
                Invoices = rows.Where(r => r.DocumentType == "Invoice").ToList()
            });
        }

        // بيفتح الملف في تاب جديد (عرض بدل تحميل) للمالك بس
        public async Task<IActionResult> Inspect(int id)
        {
            var file = await documentService.DownloadAsync(id, CurrentUserId);
            if (file is null) return NotFound();

            Response.Headers["X-Content-Type-Options"] = "nosniff";
            return File(file.Content, file.ContentType);
        }

        // لو الطلب جاي من صفحة Documents نرجع لها، غير كده نرجع لصفحة المنتج زي الأول
        private IActionResult BackTo(string? returnTo, int productId)
            => returnTo == "documents"
                ? RedirectToAction(nameof(Index))
                : RedirectToAction("Details", "Products", new { id = productId });
        #endregion

        #region Upload
        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Upload(int productId, string documentType, IFormFile? file, string? returnTo = null)
        {
            if (file is null || file.Length == 0)
            {
                TempData["Error"] = "Please choose a file.";
                return BackTo(returnTo, productId);
            }

            await using var stream = file.OpenReadStream();
            var result = await documentService.UploadAsync(new UploadDocumentDto
            {
                ProductId = productId,
                DocumentType = documentType,
                FileName = file.FileName,
                Length = file.Length,
                Content = stream
            }, CurrentUserId);

            TempData[result.Succeeded ? "Success" : "Error"] = result.Message;
            return BackTo(returnTo, productId);
        }
        #endregion

        #region Download
        public async Task<IActionResult> Download(int id)
        {
            var file = await documentService.DownloadAsync(id, CurrentUserId);
            if (file is null) return NotFound();

            // يمنع المتصفح من تخمين نوع الملف
            Response.Headers["X-Content-Type-Options"] = "nosniff";
            return File(file.Content, file.ContentType, file.FileName);
        }
        #endregion

        #region Delete
        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id, int productId, string? returnTo = null)
        {
            var result = await documentService.DeleteAsync(id, CurrentUserId);
            TempData[result.Succeeded ? "Success" : "Error"] = result.Message;
            return BackTo(returnTo, productId);
        }
        #endregion
    }
}