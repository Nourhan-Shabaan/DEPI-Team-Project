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
    }
}
