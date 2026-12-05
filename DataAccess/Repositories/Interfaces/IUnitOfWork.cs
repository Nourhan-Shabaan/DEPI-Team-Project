namespace DataAccess.Repositories.Interfaces
{
    public interface IUnitOfWork 
    {
        IBrandRepository Brands { get; }
        IProductModelRepository ProductModels { get; }
        Task<int> SaveChangesAsync();
        IProductRepository Products { get; }
        IDocumentRepository Documents { get; }
    }
}
