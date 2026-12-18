using DataAccess.Contexts;
using DataAccess.Repositories.Interfaces;

namespace DataAccess.Repositories.Classes
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly ApplicationDbContext _context;

        private readonly Lazy<IRepairRepository> _repairs;
        private readonly Lazy<IServiceCenterRepository> _serviceCenters;

        public UnitOfWork(ApplicationDbContext context)
        {
            _context = context;

            _repairs = new Lazy<IRepairRepository>(
                () => new RepairRepository(_context));

            _serviceCenters = new Lazy<IServiceCenterRepository>(
                () => new ServiceCenterRepository(_context));
        }

        public IRepairRepository Repairs => _repairs.Value;
        public IServiceCenterRepository ServiceCenters => _serviceCenters.Value;

        public async Task<int> SaveChangesAsync()
        {
            return await _context.SaveChangesAsync();
        }
    }
}