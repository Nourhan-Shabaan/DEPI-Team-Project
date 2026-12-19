namespace DataAccess.Repositories.Interfaces;

public interface IWarrantyClaimRepository : IGenericRepository<WarrantyClaim>
{
    Task<IEnumerable<WarrantyClaim>> GetAllWithDetailsAsync();
    Task<WarrantyClaim?> GetWithDetailsAsync(int id);
    Task<IEnumerable<WarrantyClaim>> GetByUserIdAsync(int userId);

    // فحوصات وجود (User و ServiceCenter مش BaseEntity فمعندهمش Repository)
    Task<bool> UserExistsAsync(int userId);
    Task<bool> ServiceCenterExistsAsync(int serviceCenterId);
    Task<IEnumerable<ServiceCenter>> GetServiceCentersAsync();
}