using DataAccess.Models;

namespace BusinessLogic.Services.Interfaces
{
    public interface IServiceCenterService
    {
        Task<IEnumerable<ServiceCenter>> GetAllServiceCentersAsync();
        Task<ServiceCenter?> GetServiceCenterByIdAsync(int id);
        Task<bool> AddServiceCenterAsync(ServiceCenter serviceCenter);
        Task<bool> UpdateServiceCenterAsync(ServiceCenter serviceCenter);
        Task<bool> DeleteServiceCenterAsync(int id);
    }
}