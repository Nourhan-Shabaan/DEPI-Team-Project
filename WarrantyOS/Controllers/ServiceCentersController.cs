using BusinessLogic.Services.Interfaces;
using DataAccess.Contexts;
using DataAccess.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace WarrantyOS.Controllers
{
    public class ServiceCentersController : Controller
    {
        private readonly IServiceCenterService _serviceCenterService;
        private readonly ApplicationDbContext _context;

        public ServiceCentersController(
            IServiceCenterService serviceCenterService,
            ApplicationDbContext context)
        {
            _serviceCenterService = serviceCenterService;
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var centers = await _serviceCenterService.GetAllServiceCentersAsync();
            return View(centers);
        }

        [HttpGet]
        public async Task<IActionResult> Details(int id)
        {
            var center = await _serviceCenterService.GetServiceCenterByIdAsync(id);
            if (center == null)
                return NotFound();

            var assignedClaims = await _context.Set<WarrantyClaim>()
                .Include(c => c.Product)
                .Include(c => c.User)
                .Where(c => c.ServiceCenterID == id)
                .OrderByDescending(c => c.SubmissionDate)
                .ToListAsync();

            ViewBag.AssignedClaims = assignedClaims;
            return View(center);
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(ServiceCenter serviceCenter)
        {
            if (!ModelState.IsValid)
                return View(serviceCenter);

            var result = await _serviceCenterService.AddServiceCenterAsync(serviceCenter);

            if (result)
                return RedirectToAction(nameof(Index));

            return View(serviceCenter);
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var center = await _serviceCenterService.GetServiceCenterByIdAsync(id);

            if (center == null)
                return NotFound();

            return View(center);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, ServiceCenter serviceCenter)
        {
            if (id != serviceCenter.ServiceCenterID)
                return BadRequest();

            if (!ModelState.IsValid)
                return View(serviceCenter);

            var result = await _serviceCenterService.UpdateServiceCenterAsync(serviceCenter);

            if (result)
                return RedirectToAction(nameof(Index));

            return View(serviceCenter);
        }

        [HttpGet]
        public async Task<IActionResult> Delete(int id)
        {
            var center = await _serviceCenterService.GetServiceCenterByIdAsync(id);

            if (center == null)
                return NotFound();

            return View(center);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var result = await _serviceCenterService.DeleteServiceCenterAsync(id);

            if (!result)
                return NotFound();

            return RedirectToAction(nameof(Index));
        }
    }
}