namespace DataAccess.Repositories.Interfaces
{
    public interface IProductModelRepository : IGenericRepository<ProductModel>
    {
        Task<IEnumerable<ProductModel>> GetAllWithBrandAsync();
        Task<ProductModel?> GetWithBrandAsync(int id);
        Task<bool> HasModelsForBrandAsync(int brandId);
        Task<bool> HasProductsAsync(int modelId);
    }
}
