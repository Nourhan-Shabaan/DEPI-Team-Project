namespace DataAccess.Repositories.Classes
{
    public class ProductRepository : GenericRepository<Product>, IProductRepository
    {
        public ProductRepository(ApplicationDbContext context) : base(context) { }

        public async Task<IEnumerable<Product>> GetAllWithModelAsync()
            => await _dbSet
                .AsNoTracking()
                .Include(p => p.ProductModel).ThenInclude(m => m.Brand)
                .Where(p => !p.IsDeleted)
                .ToListAsync();

        public async Task<Product?> GetWithModelAsync(int id)
            => await _dbSet
                .AsNoTracking()
                .Include(p => p.ProductModel).ThenInclude(m => m.Brand)
                .FirstOrDefaultAsync(p => p.Id == id && !p.IsDeleted);

        public async Task<IEnumerable<Product>> GetAllByOwnerAsync(int ownerId)
            => await _dbSet
                .AsNoTracking()
                .Include(p => p.ProductModel)
                    .ThenInclude(m => m.Brand)
                .Where(p => p.CurrentOwnerId == ownerId && !p.IsDeleted)
                .ToListAsync();

        public async Task<Product?> GetByIdForOwnerAsync(int id, int ownerId)
            => await _dbSet
                .Include(p => p.ProductModel)
                    .ThenInclude(m => m.Brand)
                .Include(p => p.Passport)
                .Include(p => p.Documents.Where(d => !d.IsDeleted))
                .FirstOrDefaultAsync(p => p.Id == id
                                       && p.CurrentOwnerId == ownerId
                                       && !p.IsDeleted);

        public async Task<bool> SerialExistsAsync(int ownerId, string serialNumber, int? excludeId = null)
            => await _dbSet.AnyAsync(p => p.CurrentOwnerId == ownerId
                                       && p.SerialNumber == serialNumber
                                       && !p.IsDeleted
                                       && (excludeId == null || p.Id != excludeId));

        public async Task<Product?> GetByPublicTokenAsync(string token)
            => await _dbSet
                .AsNoTracking()
                .Include(p => p.ProductModel)
                    .ThenInclude(m => m.Brand)
                .Include(p => p.Passport)
                .FirstOrDefaultAsync(p => !p.IsDeleted
                                       && p.Passport != null
                                       && !p.Passport.IsDeleted
                                       && p.Passport.PublicToken == token);
    }
}
