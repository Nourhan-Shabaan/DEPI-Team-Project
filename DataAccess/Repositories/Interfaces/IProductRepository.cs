namespace DataAccess.Repositories.Interfaces
{
    public interface IProductRepository : IGenericRepository<Product>
    {
        Task<IEnumerable<Product>> GetAllWithModelAsync();
        Task<Product?> GetWithModelAsync(int id);
    }
}
