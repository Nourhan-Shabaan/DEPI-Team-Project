using BusinessLogic.DTOS;
using BusinessLogic.DTOS.WarrantyDtos;
using BusinessLogic.Factories;
using BusinessLogic.Helpers;
using BusinessLogic.Services.Interfaces;
using DataAccess.Enums;
using DataAccess.Repositories.Interfaces;
namespace BusinessLogic.Services.Classes
{

    public class WarrantyService(IUnitOfWork unitOfWork) : IWarrantyService
    {
        public async Task<IEnumerable<WarrantyDto>> GetAllAsync()
        {
            var warranties = await unitOfWork.Warranties.GetAllWithProductAsync();
            return warranties.Select(w => w.ToDto());
        }

        public async Task<WarrantyDto?> GetDetailsAsync(int id)
        {
            var warranty = await unitOfWork.Warranties.GetWithProductAsync(id);
            return warranty?.ToDto();
        }

        public async Task<UpdateWarrantyDto?> GetForEditAsync(int id)
        {
            var warranty = await unitOfWork.Warranties.GetByIdAsync(id);
            return warranty?.ToUpdateDto();
        }
        #region Drp Ls
        public async Task<IEnumerable<ProductOptionDto>> GetProductOptionsAsync()
        {
            var products = await unitOfWork.Products.GetAllWithModelAsync();
            return products
                .OrderBy(p => p.ProductName)
                .Select(p => new ProductOptionDto
                {
                    Id = p.Id,
                    DisplayName = $"{p.ProductModel.Brand.BrandName} {p.ProductName} — SN: {p.SerialNumber}"
                });
        }
        #endregion

        #region Create
        public async Task<ServiceResult> CreateAsync(CreateWarrantyDto dto)
        {
            var error = await ValidateAsync(dto.ProductID, dto.StartDate, dto.EndDate, dto.WarrantyType, excludeId: null);
            if (error is not null) return ServiceResult.Fail(error);

            await unitOfWork.Warranties.AddAsync(dto.ToEntity());
            await unitOfWork.SaveChangesAsync();

            return ServiceResult.Success("Warranty created successfully.");
        }
        #endregion

        #region Update
        public async Task<ServiceResult> UpdateAsync(UpdateWarrantyDto dto)
        {
            var warranty = await unitOfWork.Warranties.GetByIdAsync(dto.Id);
            if (warranty is null)
                return ServiceResult.Fail("Warranty not found.");

            var error = await ValidateAsync(dto.ProductID, dto.StartDate, dto.EndDate, dto.WarrantyType, excludeId: dto.Id);
            if (error is not null) return ServiceResult.Fail(error);

            dto.UpdateEntity(warranty);
            unitOfWork.Warranties.Update(warranty);
            await unitOfWork.SaveChangesAsync();

            return ServiceResult.Success("Warranty updated successfully.");
        }
        #endregion

        #region Delete
        public async Task<ServiceResult> DeleteAsync(int id)
        {
            var warranty = await unitOfWork.Warranties.GetByIdAsync(id);
            if (warranty is null)
                return ServiceResult.Fail("Warranty not found.");

            unitOfWork.Warranties.Delete(warranty);
            await unitOfWork.SaveChangesAsync();

            return ServiceResult.Success("Warranty deleted successfully.");
        }
        #endregion


        #region Warranty Validation
        public async Task<WarrantyValidationResult> ValidateProductWarrantyAsync(int productId, DateTime? onDate = null)
        {
            var date = onDate ?? DateTime.Now; //time need to check in
            var warranties = (await unitOfWork.Warranties.GetByProductIdAsync(productId)).ToList();

            if (warranties.Count == 0)
                return new WarrantyValidationResult
                {
                    IsValid = false,
                    Status = "NoWarranty",
                    Message = "This product has no warranty."
                };

            // choose the warranty that has the latest expiration date.
            var active = warranties
                .Where(w => WarrantyStatusCalculator.Calculate(w.StartDate, w.EndDate, date) == WarrantyStatus.Active)
                .OrderByDescending(w => w.EndDate)
                .FirstOrDefault();

            if (active is not null)
                return new WarrantyValidationResult
                {
                    IsValid = true,
                    Status = nameof(WarrantyStatus.Active),
                    Message = $"Warranty is active until {active.EndDate:dd MMM yyyy}.",
                    WarrantyId = active.Id,
                    EndDate = active.EndDate
                };

            // The nearest warranty will begin.
            var upcoming = warranties
                .Where(w => WarrantyStatusCalculator.Calculate(w.StartDate, w.EndDate, date) == WarrantyStatus.NotStarted)
                .OrderBy(w => w.StartDate)
                .FirstOrDefault();

            if (upcoming is not null)
                return new WarrantyValidationResult
                {
                    IsValid = false,
                    Status = nameof(WarrantyStatus.NotStarted),
                    Message = $"Warranty has not started yet. It starts on {upcoming.StartDate:dd MMM yyyy}.",
                    WarrantyId = upcoming.Id,
                    EndDate = upcoming.EndDate
                };

            // the latest expired W
            var last = warranties.OrderByDescending(w => w.EndDate).First();
            return new WarrantyValidationResult
            {
                IsValid = false,
                Status = nameof(WarrantyStatus.Expired),
                Message = $"Warranty expired on {last.EndDate:dd MMM yyyy}.",
                WarrantyId = last.Id,
                EndDate = last.EndDate
            };
        }
        #endregion

        #region Helpers [Not Compelete]
        private async Task<string?> ValidateAsync(
           int productId, DateTime start, DateTime end, WarrantyType type, int? excludeId)
        {
            if (end.Date <= start.Date)
                return "End date must be after the start date.";

            if (!Enum.IsDefined(type))
                return "Invalid warranty type.";


            if (await unitOfWork.Products.GetByIdAsync(productId) is null)
                return "Selected product does not exist.";

            // Prevent overlapping warranties of the same type for a product.
            var overlaps = await unitOfWork.Warranties.AnyAsync(w =>
                w.ProductID == productId
                && w.WarrantyType == type
                && (excludeId == null || w.Id != excludeId)
                && w.StartDate <= end.Date
                && w.EndDate >= start.Date);

            if (overlaps)
                return "This product already has a warranty of the same type that overlaps these dates.";

            return null;
        }
        #endregion

    }
}
