using DataAccess.Contexts;
using DataAccess.Models;
using DataAccess.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace DataAccess.Repositories.Classes
{
    public class ServiceCenterRepository : IServiceCenterRepository
    {
        private readonly ApplicationDbContext _context;

        public ServiceCenterRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<ServiceCenter>> GetAllAsync()
        {
            return await _context.ServiceCenters
                .Include(s => s.Repairs)
                .ToListAsync();
        }

        public async Task<ServiceCenter?> GetByIdAsync(int id)
        {
            return await _context.ServiceCenters
                .Include(s => s.Repairs)
                .FirstOrDefaultAsync(s => s.ServiceCenterID == id);
        }

        public async Task AddAsync(ServiceCenter serviceCenter)
        {
            await _context.ServiceCenters.AddAsync(serviceCenter);
        }

        public void Update(ServiceCenter serviceCenter)
        {
            _context.ServiceCenters.Update(serviceCenter);
        }

        public void Delete(ServiceCenter serviceCenter)
        {
            _context.ServiceCenters.Remove(serviceCenter);
        }
    }
}