using DataAccess.Contexts;
using DataAccess.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using UserAdministration.DataAccess.Models;

namespace WarrantyOS.Controllers
{
    [Authorize]
    public class OwnershipTransferController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        public OwnershipTransferController(
            ApplicationDbContext context,
            UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var currentUser = await _userManager.GetUserAsync(User);
            if (currentUser == null)
                return Challenge();

            var isAdmin = User.IsInRole("Admin");

            var query = _context.Set<Product>()
                .Include(p => p.CurrentOwner)
                .AsQueryable();

            if (!isAdmin)
            {
                query = query.Where(p => p.CurrentOwnerId == currentUser.Id);
            }

            var products = await query.ToListAsync();
            return View(products);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Transfer(int productId, string newOwnerEmail)
        {
            if (string.IsNullOrWhiteSpace(newOwnerEmail))
            {
                TempData["Error"] = "Please enter the new owner's email address.";
                return RedirectToAction(nameof(Index));
            }

            var currentUser = await _userManager.GetUserAsync(User);
            if (currentUser == null)
                return Challenge();

            var product = await _context.Set<Product>()
                .FirstOrDefaultAsync(p => p.Id == productId);

            if (product == null)
            {
                TempData["Error"] = "Product not found.";
                return RedirectToAction(nameof(Index));
            }

            var isAdmin = User.IsInRole("Admin");
            if (!isAdmin && product.CurrentOwnerId != currentUser.Id)
            {
                TempData["Error"] = "You can only transfer products that you own.";
                return RedirectToAction(nameof(Index));
            }

            var newOwner = await _userManager.FindByEmailAsync(newOwnerEmail.Trim());
            if (newOwner == null)
            {
                TempData["Error"] = $"No registered user found with email '{newOwnerEmail}'.";
                return RedirectToAction(nameof(Index));
            }

            if (newOwner.Id == product.CurrentOwnerId)
            {
                TempData["Error"] = "This user already owns the selected product.";
                return RedirectToAction(nameof(Index));
            }

            product.CurrentOwnerId = newOwner.Id;
            await _context.SaveChangesAsync();

            TempData["Success"] = $"Ownership of '{product.Name}' has been transferred to {newOwner.Email} successfully!";
            return RedirectToAction(nameof(Index));
        }
    }
}