using BusinessLogic.Services.Interfaces;
using DataAccess.Models.Repairs;
using DataAccess.Repositories.Interfaces;

namespace BusinessLogic.Services.Classes
{
    public class RepairService : IRepairService
    {
        private readonly IUnitOfWork _unitOfWork;

        public RepairService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<IEnumerable<Repair>> GetAllRepairsAsync()
        {
            return await _unitOfWork.Repairs.GetAllAsync();
        }

        public async Task<Repair?> GetRepairByIdAsync(int id)
        {
            return await _unitOfWork.Repairs.GetByIdAsync(id);
        }

        public async Task<bool> AddRepairAsync(Repair repair)
        {
            await _unitOfWork.Repairs.AddAsync(repair);

            return await _unitOfWork.SaveChangesAsync() > 0;
        }

        public async Task<bool> UpdateRepairAsync(Repair repair)
        {
            var existingRepair = await _unitOfWork.Repairs
                .GetByIdAsync(repair.RepairID);

            if (existingRepair == null)
                return false;

            existingRepair.Diagnosis = repair.Diagnosis;
            existingRepair.RepairDetails = repair.RepairDetails;
            existingRepair.RepairCost = repair.RepairCost;
            existingRepair.RepairDate = repair.RepairDate;
            existingRepair.Status = repair.Status;
            existingRepair.ServiceCenterID = repair.ServiceCenterID;

            _unitOfWork.Repairs.Update(existingRepair);

            return await _unitOfWork.SaveChangesAsync() > 0;
        }

        public async Task<bool> DeleteRepairAsync(int id)
        {
            var repair = await _unitOfWork.Repairs.GetByIdAsync(id);

            if (repair == null)
                return false;

            _unitOfWork.Repairs.Delete(repair);

            return await _unitOfWork.SaveChangesAsync() > 0;
        }
    }
}