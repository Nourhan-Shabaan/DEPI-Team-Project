using System.Threading.Tasks;

namespace DataAccess.Repositories.Interfaces
{
    public interface IUnitOfWork
    {
        IRepairRepository Repairs { get; }

        IServiceCenterRepository ServiceCenters { get; }

        Task<int> SaveChangesAsync();
    }
}