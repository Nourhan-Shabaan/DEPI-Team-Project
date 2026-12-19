using BusinessLogic.Services.Interfaces;
using DataAccess.Contexts;
using DataAccess.Enums;
using DataAccess.Models;
using DataAccess.Models.Repairs;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace WarrantyOS.Controllers
{
    public class RepairsController : Controller
    {
        private readonly IRepairService _repairService;
        private readonly IServiceCenterService _serviceCenterService;
        private readonly IClaimService _claimService;
        private readonly ApplicationDbContext _context;

        public RepairsController(
            IRepairService repairService,
            IServiceCenterService serviceCenterService,
            IClaimService claimService,
            ApplicationDbContext context)
        {
            _repairService = repairService;
            _serviceCenterService = serviceCenterService;
            _claimService = claimService;
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var repairs = await _repairService.GetAllRepairsAsync();
            return View(repairs);
        }

        public async Task<IActionResult> Details(int id)
        {
            var repair = await _repairService.GetRepairByIdAsync(id);
            if (repair == null)
                return NotFound();

            if (repair.WarrantyClaimID > 0)
            {
                ViewBag.Claim = await _context.Set<WarrantyClaim>()
                    .Include(c => c.Product)
                    .FirstOrDefaultAsync(c => c.Id == repair.WarrantyClaimID);
            }

            return View(repair);
        }

        public async Task<IActionResult> Create(int? claimId, int? serviceCenterId)
        {
            await LoadServiceCenters();

            var model = new Repair
            {
                RepairDate = DateTime.Now,
                WarrantyClaimID = claimId ?? 0,
                ServiceCenterID = serviceCenterId ?? 0,
                Status = RepairStatus.InProgress
            };

            return View(model);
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
                await SyncClaimStatusAsync(repair);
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
            {
                await SyncClaimStatusAsync(repair);
                return RedirectToAction(nameof(Index));
            }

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

        private async Task SyncClaimStatusAsync(Repair repair)
        {
            if (repair.WarrantyClaimID <= 0)
                return;

            if (repair.Status == RepairStatus.InProgress)
                await _claimService.UpdateStatusAsync(repair.WarrantyClaimID, ClaimStatus.InProgress);
            else if (repair.Status == RepairStatus.Completed)
                await _claimService.UpdateStatusAsync(repair.WarrantyClaimID, ClaimStatus.Completed);
        }

        private async Task LoadServiceCenters()
        {
            var centers = await _serviceCenterService.GetAllServiceCentersAsync();
            ViewBag.ServiceCenters = new SelectList(centers, "ServiceCenterID", "CenterName");
        }
    }
}