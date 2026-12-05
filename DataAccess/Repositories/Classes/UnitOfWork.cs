namespace DataAccess.Repositories.Classes
{
    public class UnitOfWork : IUnitOfWork
    {

        private readonly Lazy<IDocumentRepository> _documents;
        private readonly ApplicationDbContext _context;

        private readonly Lazy<IBrandRepository> _brands;
        private readonly Lazy<IProductModelRepository> _productModels;
        private readonly Lazy<IProductRepository> _products;

        public UnitOfWork(ApplicationDbContext context)
        {
            _context = context;
            _brands = new Lazy<IBrandRepository>(() => new BrandRepository(_context));
            _productModels = new Lazy<IProductModelRepository>(() => new ProductModelRepository(_context));
            _products = new Lazy<IProductRepository>(() => new ProductRepository(_context));
            _documents = new Lazy<IDocumentRepository>(() => new DocumentRepository(_context));
        }

        public IBrandRepository Brands => _brands.Value;
        public IDocumentRepository Documents => _documents.Value;

        public IProductModelRepository ProductModels => _productModels.Value;
        public IProductRepository Products => _products.Value;

        public async Task<int> SaveChangesAsync()
            => await _context.SaveChangesAsync();
    }
}
