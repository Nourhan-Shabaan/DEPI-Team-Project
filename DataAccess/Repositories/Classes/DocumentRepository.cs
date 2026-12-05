namespace DataAccess.Repositories.Classes
{
    public class DocumentRepository : GenericRepository<Document>, IDocumentRepository
    {
        public DocumentRepository(ApplicationDbContext context) : base(context) { }

        public async Task<IEnumerable<Document>> GetAllByProductAsync(int productId)
            => await _dbSet
                .AsNoTracking()
                .Where(d => d.ProductId == productId && !d.IsDeleted)
                .OrderByDescending(d => d.CreatedOn)
                .ToListAsync();

        public async Task<Document?> GetByIdForOwnerAsync(int id, int ownerId)
            => await _dbSet
                .Include(d => d.Product)
                .FirstOrDefaultAsync(d => d.Id == id
                                       && !d.IsDeleted
                                       && !d.Product.IsDeleted
                                       && d.Product.CurrentOwnerId == ownerId);
    }
}