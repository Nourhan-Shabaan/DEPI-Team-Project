namespace DataAccess.Repositories.Classes;
using UserAdministration.DataAccess.Models;
public class WarrantyClaimRepository : GenericRepository<WarrantyClaim>, IWarrantyClaimRepository
{
    public WarrantyClaimRepository(ApplicationDbContext context) : base(context) { }

    private IQueryable<WarrantyClaim> WithDetails()
        => _dbSet
            .Include(c => c.Product).ThenInclude(p => p.ProductModel).ThenInclude(m => m.Brand)
            .Include(c => c.User)
            .Include(c => c.ServiceCenter)
            .Where(c => !c.IsDeleted);

    public async Task<IEnumerable<WarrantyClaim>> GetAllWithDetailsAsync()
        => await WithDetails().AsNoTracking()
            .OrderByDescending(c => c.SubmissionDate)
            .ToListAsync();

    public async Task<WarrantyClaim?> GetWithDetailsAsync(int id)
        => await WithDetails().FirstOrDefaultAsync(c => c.Id == id);

    public async Task<IEnumerable<WarrantyClaim>> GetByUserIdAsync(int userId)
        => await WithDetails().AsNoTracking()
            .Where(c => c.UserID == userId)
            .OrderByDescending(c => c.SubmissionDate)
            .ToListAsync();

    public async Task<bool> UserExistsAsync(int userId)
         => await _context.Users.AnyAsync(u => u.Id == userId);

    public async Task<bool> ServiceCenterExistsAsync(int serviceCenterId)
        => await _context.Set<ServiceCenter>().AnyAsync(s => s.ServiceCenterID == serviceCenterId);

    public async Task<IEnumerable<ServiceCenter>> GetServiceCentersAsync()
        => await _context.Set<ServiceCenter>().AsNoTracking().OrderBy(s => s.CenterName).ToListAsync();
}