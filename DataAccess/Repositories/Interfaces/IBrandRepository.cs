namespace DataAccess.Repositories.Interfaces
{
    public interface IBrandRepository : IGenericRepository<Brand>
    {
        Task<Brand?> GetByNameAsync(string name);
        Task<Brand?> GetWithModelsAsync(int id);
        Task<IEnumerable<Brand>> GetAllWithModelsAsync();
    }
}
