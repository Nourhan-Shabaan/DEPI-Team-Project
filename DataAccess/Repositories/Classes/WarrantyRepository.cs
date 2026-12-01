namespace DataAccess.Repositories.Classes
{
    public class WarrantyRepository : GenericRepository<Warranty>, IWarrantyRepository
    {
        public WarrantyRepository(ApplicationDbContext context) : base(context) { }

        public async Task<IEnumerable<Warranty>> GetAllWithProductAsync()
            => await _dbSet
                .AsNoTracking()
                .Include(w => w.Product).ThenInclude(p => p.ProductModel).ThenInclude(m => m.Brand)
                .Where(w => !w.IsDeleted)
                .ToListAsync();

        public async Task<Warranty?> GetWithProductAsync(int id)
            => await _dbSet
                .Include(w => w.Product).ThenInclude(p => p.ProductModel).ThenInclude(m => m.Brand)
                .FirstOrDefaultAsync(w => w.Id == id && !w.IsDeleted);

        public async Task<IEnumerable<Warranty>> GetByProductIdAsync(int productId)
            => await _dbSet
                .AsNoTracking()
                .Where(w => w.ProductID == productId && !w.IsDeleted)
                .ToListAsync();
    }
}
