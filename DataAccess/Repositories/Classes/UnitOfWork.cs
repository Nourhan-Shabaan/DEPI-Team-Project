namespace DataAccess.Repositories.Classes
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly ApplicationDbContext _context;

        private readonly Lazy<IBrandRepository> _brands;
        private readonly Lazy<IProductModelRepository> _productModels;
        private readonly Lazy<IWarrantyRepository> _warranties;
        private readonly Lazy<IProductRepository> _products;
        private readonly Lazy<IWarrantyClaimRepository> _claims;

        public UnitOfWork(ApplicationDbContext context)
        {
            _context = context;
            _brands = new Lazy<IBrandRepository>(() => new BrandRepository(_context));
            _productModels = new Lazy<IProductModelRepository>(() => new ProductModelRepository(_context));
            _warranties = new Lazy<IWarrantyRepository>(() => new WarrantyRepository(_context));
            _products = new Lazy<IProductRepository>(() => new ProductRepository(_context));
            _claims = new Lazy<IWarrantyClaimRepository>(() => new WarrantyClaimRepository(_context));
        }

        public IBrandRepository Brands => _brands.Value;
        public IProductModelRepository ProductModels => _productModels.Value;
        public IWarrantyRepository Warranties => _warranties.Value;
        public IProductRepository Products => _products.Value;
        public IWarrantyClaimRepository Claims => _claims.Value;
        public async Task<int> SaveChangesAsync()
            => await _context.SaveChangesAsync();
    }
}
