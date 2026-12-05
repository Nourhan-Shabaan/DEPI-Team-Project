using BusinessLogic.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WarrantyOS.ViewModels.ProductViewModels;

namespace WarrantyOS.Controllers
{
    // صفحة عامة: مفيهاش تسجيل دخول
    [AllowAnonymous]
    public class PublicController(IProductService productService) : Controller
    {
        [Route("public/product/{token}")]
        public async Task<IActionResult> Product(string token)
        {
            var p = await productService.GetPublicAsync(token);
            if (p is null) return NotFound();

            return View(new PublicProductViewModel
            {
                Name = p.Name,
                BrandName = p.BrandName,
                ModelName = p.ModelName,
                Category = p.Category,
                MaskedSerial = p.MaskedSerial,
                RegisteredOn = p.RegisteredOn
            });
        }
    }
}