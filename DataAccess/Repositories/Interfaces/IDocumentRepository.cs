namespace DataAccess.Repositories.Interfaces
{
    public interface IDocumentRepository : IGenericRepository<Document>
    {
        // مستندات منتج معين
        Task<IEnumerable<Document>> GetAllByProductAsync(int productId);

        // مستند واحد بشرط إن المنتج بتاع المالك ده (حماية التحميل والحذف)
        Task<Document?> GetByIdForOwnerAsync(int id, int ownerId);
    }
}