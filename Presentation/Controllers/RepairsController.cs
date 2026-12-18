
using BusinessLogic.Services.Interfaces;
using DataAccess.Models.Repairs;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Presentation.Controllers
{
    public class RepairsController : Controller
    {
        private readonly IRepairService _repairService;
        private readonly IServiceCenterService _serviceCenterService;

        public RepairsController(
            IRepairService repairService,
            IServiceCenterService serviceCenterService)
        {
            _repairService = repairService;
            _serviceCenterService = serviceCenterService;
        }

        public async Task<IActionResult> Index()
        {
            var repairs = await _repairService.GetAllRepairsAsync();

            return View(repairs);
        }

        public async Task<IActionResult> Create()
        {
            await LoadServiceCenters();

            return View();
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Repair repair)
        {
            if (!ModelState.IsValid)
            {
                await LoadServiceCenters();
                return View(repair);
            }

            var result = await _repairService.AddRepairAsync(repair);

            if (result)
            {
                return RedirectToAction(nameof(Index));
            }

            ModelState.AddModelError("", "Failed to save repair.");

            await LoadServiceCenters();
            return View(repair);
        }


        public async Task<IActionResult> Edit(int id)
        {
            var repair = await _repairService.GetRepairByIdAsync(id);

            if (repair == null)
                return NotFound();

            await LoadServiceCenters();

            return View(repair);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(Repair repair)
        {
            if (!ModelState.IsValid)
            {
                await LoadServiceCenters();
                return View(repair);
            }

            var result = await _repairService.UpdateRepairAsync(repair);

            if (result)
                return RedirectToAction(nameof(Index));

            ModelState.AddModelError("", "Failed to update repair.");

            await LoadServiceCenters();

            return View(repair);
        }

        public async Task<IActionResult> Delete(int id)
        {
            var repair = await _repairService.GetRepairByIdAsync(id);

            if (repair == null)
                return NotFound();

            return View(repair);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            await _repairService.DeleteRepairAsync(id);

            return RedirectToAction(nameof(Index));
        }


        private async Task LoadServiceCenters()
        {
            var centers = await _serviceCenterService.GetAllServiceCentersAsync();

            ViewBag.ServiceCenters = new SelectList(
                centers,
                "ServiceCenterID",
                "CenterName"
            );
        }
    }
}
