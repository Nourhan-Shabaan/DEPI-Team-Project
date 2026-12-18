using DataAccess.Models.Repairs;

namespace BusinessLogic.Services.Interfaces
{
    public interface IRepairService
    {
        Task<IEnumerable<Repair>> GetAllRepairsAsync();
        Task<Repair?> GetRepairByIdAsync(int id);
        Task<bool> AddRepairAsync(Repair repair);
        Task<bool> UpdateRepairAsync(Repair repair);
        Task<bool> DeleteRepairAsync(int id);
    }
}