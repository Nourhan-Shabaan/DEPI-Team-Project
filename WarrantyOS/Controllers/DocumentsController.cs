using BusinessLogic.DTOS.DocumentDtos;
using BusinessLogic.Services.Interfaces;
using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace WarrantyOS.Controllers
{
    [Authorize]
    public class DocumentsController(IDocumentService documentService) : Controller
    {
        // مؤقت: هيتبدل بالمستخدم الحقيقي لما الـ Login يجهز
        private int CurrentUserId => int.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out var id) ? id : 0;

        #region Upload
        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Upload(int productId, string documentType, IFormFile? file)
        {
            if (file is null || file.Length == 0)
            {
                TempData["Error"] = "Please choose a file.";
                return RedirectToAction("Details", "Products", new { id = productId });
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
            return RedirectToAction("Details", "Products", new { id = productId });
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
        public async Task<IActionResult> Delete(int id, int productId)
        {
            var result = await documentService.DeleteAsync(id, CurrentUserId);
            TempData[result.Succeeded ? "Success" : "Error"] = result.Message;
            return RedirectToAction("Details", "Products", new { id = productId });
        }
        #endregion
    }
}