namespace DataAccess.Repositories.Interfaces
{
    public interface IWarrantyRepository : IGenericRepository<Warranty>
    {
        Task<IEnumerable<Warranty>> GetAllWithProductAsync();
        Task<Warranty?> GetWithProductAsync(int id);
        Task<IEnumerable<Warranty>> GetByProductIdAsync(int productId);
    }
}
