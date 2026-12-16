namespace DataAccess.Repositories.Interfaces
{
    public interface IProductRepository : IGenericRepository<Product>
    {
        // Used by WarrantyService
        Task<IEnumerable<Product>> GetAllWithModelAsync();
        Task<Product?> GetWithModelAsync(int id);

        // Used by ProductService & DocumentService
        Task<IEnumerable<Product>> GetAllByOwnerAsync(int ownerId);
        Task<Product?> GetByIdForOwnerAsync(int id, int ownerId);
        Task<bool> SerialExistsAsync(int ownerId, string serialNumber, int? excludeId = null);
        Task<Product?> GetByPublicTokenAsync(string token);
    }
}
