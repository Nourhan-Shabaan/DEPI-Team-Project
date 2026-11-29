namespace DataAccess.Repositories.Classes
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly ApplicationDbContext _context;

        private readonly Lazy<IBrandRepository> _brands;
        private readonly Lazy<IProductModelRepository> _productModels;

        public UnitOfWork(ApplicationDbContext context)
        {
            _context = context;
            _brands = new Lazy<IBrandRepository>(() => new BrandRepository(_context));
            _productModels = new Lazy<IProductModelRepository>(() => new ProductModelRepository(_context));
        }

        public IBrandRepository Brands => _brands.Value;
        public IProductModelRepository ProductModels => _productModels.Value;

        public async Task<int> SaveChangesAsync()
            => await _context.SaveChangesAsync();
    }
}
