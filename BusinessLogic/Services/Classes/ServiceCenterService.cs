using BusinessLogic.Services.Interfaces;
using DataAccess.Models;
using DataAccess.Repositories.Interfaces;

namespace BusinessLogic.Services.Classes
{
    public class ServiceCenterService : IServiceCenterService
    {
        private readonly IUnitOfWork _unitOfWork;

        public ServiceCenterService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<IEnumerable<ServiceCenter>> GetAllServiceCentersAsync()
        {
            return await _unitOfWork.ServiceCenters.GetAllAsync();
        }

        public async Task<ServiceCenter?> GetServiceCenterByIdAsync(int id)
        {
            return await _unitOfWork.ServiceCenters.GetByIdAsync(id);
        }

        public async Task<bool> AddServiceCenterAsync(ServiceCenter serviceCenter)
        {
            await _unitOfWork.ServiceCenters.AddAsync(serviceCenter);

            return await _unitOfWork.SaveChangesAsync() > 0;
        }

        public async Task<bool> UpdateServiceCenterAsync(ServiceCenter serviceCenter)
        {
            var existingCenter = await _unitOfWork.ServiceCenters
                .GetByIdAsync(serviceCenter.ServiceCenterID);

            if (existingCenter == null)
                return false;

            existingCenter.CenterName = serviceCenter.CenterName;
            existingCenter.PhoneNumber = serviceCenter.PhoneNumber;
            existingCenter.Email = serviceCenter.Email;
            existingCenter.CenterStatus = serviceCenter.CenterStatus;
            existingCenter.Country = serviceCenter.Country;
            existingCenter.City = serviceCenter.City;
            existingCenter.Street = serviceCenter.Street;

            _unitOfWork.ServiceCenters.Update(existingCenter);

            return await _unitOfWork.SaveChangesAsync() > 0;
        }

        public async Task<bool> DeleteServiceCenterAsync(int id)
        {
            var center = await _unitOfWork.ServiceCenters.GetByIdAsync(id);

            if (center == null)
                return false;

            _unitOfWork.ServiceCenters.Delete(center);

            return await _unitOfWork.SaveChangesAsync() > 0;
        }
    }
}