using DataAccess.Contexts;
using DataAccess.Models.Repairs;
using DataAccess.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace DataAccess.Repositories.Classes
{
    public class RepairRepository : IRepairRepository
    {
        private readonly ApplicationDbContext _context;

        public RepairRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Repair>> GetAllAsync()
        {
            return await _context.Repairs
                .Include(r => r.ServiceCenter)
                .ToListAsync();
        }

        public async Task<Repair?> GetByIdAsync(int id)
        {
            return await _context.Repairs
                .Include(r => r.ServiceCenter)
                .FirstOrDefaultAsync(r => r.RepairID == id);
        }

        public async Task AddAsync(Repair repair)
        {
            await _context.Repairs.AddAsync(repair);
        }

        public void Update(Repair repair)
        {
            _context.Repairs.Update(repair);
        }

        public void Delete(Repair repair)
        {
            _context.Repairs.Remove(repair);
        }
    }
}