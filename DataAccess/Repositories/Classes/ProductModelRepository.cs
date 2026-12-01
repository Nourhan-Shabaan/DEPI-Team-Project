namespace DataAccess.Repositories.Classes
{
    public class ProductModelRepository : GenericRepository<ProductModel>, IProductModelRepository
    {
        public ProductModelRepository(ApplicationDbContext context) : base(context) { }

        public async Task<IEnumerable<ProductModel>> GetAllWithBrandAsync()
            => await _dbSet
                .Include(m => m.Brand)
                .Where(m => !m.IsDeleted)
                .ToListAsync();

        public async Task<ProductModel?> GetWithBrandAsync(int id)
            => await _dbSet
                .Include(m => m.Brand)
                .FirstOrDefaultAsync(m => m.Id == id && !m.IsDeleted);

        public async Task<bool> HasModelsForBrandAsync(int brandId)
            => await _dbSet.AnyAsync(m => m.BrandID == brandId && !m.IsDeleted);

        public async Task<bool> HasProductsAsync(int modelId)
            => await _context.Set<Product>().AnyAsync(p => p.ProductModelID == modelId && !p.IsDeleted);
    }
}
