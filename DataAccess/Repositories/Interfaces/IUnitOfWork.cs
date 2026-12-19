namespace DataAccess.Repositories.Interfaces
{
    public interface IUnitOfWork
    {
        IBrandRepository Brands { get; }
        IProductModelRepository ProductModels { get; }
        IWarrantyRepository Warranties { get; }
        IProductRepository Products { get; }
        IDocumentRepository Documents { get; }
        IServiceCenterRepository ServiceCenters { get; }
        IRepairRepository Repairs { get; }
        IWarrantyClaimRepository Claims { get; }
        Task<int> SaveChangesAsync();
    }
}