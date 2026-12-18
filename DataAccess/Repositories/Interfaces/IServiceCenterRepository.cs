using DataAccess.Models;

namespace DataAccess.Repositories.Interfaces
{
    public interface IServiceCenterRepository
    {
        Task<IEnumerable<ServiceCenter>> GetAllAsync();
        Task<ServiceCenter?> GetByIdAsync(int id);
        Task AddAsync(ServiceCenter serviceCenter);
        void Update(ServiceCenter serviceCenter);
        void Delete(ServiceCenter serviceCenter);
    }
}