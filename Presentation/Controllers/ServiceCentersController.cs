using BusinessLogic.Services.Interfaces;
using DataAccess.Models;
using Microsoft.AspNetCore.Mvc;

namespace Presentation.Controllers
{
    public class ServiceCentersController : Controller
    {
        private readonly IServiceCenterService _serviceCenterService;

        public ServiceCentersController(IServiceCenterService serviceCenterService)
        {
            _serviceCenterService = serviceCenterService;
        }

        public async Task<IActionResult> Index()
        {
            var centers = await _serviceCenterService.GetAllServiceCentersAsync();

            return View(centers);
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