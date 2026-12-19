using BusinessLogic.DTOS.WarrantyDtos;
using BusinessLogic.Helpers;
using DataAccess.Models;
namespace BusinessLogic.Factories
{
    public static class WarrantyFactory
    {
        public static WarrantyDto ToDto(this Warranty w)
        {
            var status = WarrantyStatusCalculator.Calculate(w.StartDate, w.EndDate);
            var remaining = (w.EndDate.Date - DateTime.Now.Date).Days;

            return new WarrantyDto
            {
                Id = w.Id,
                ProductID = w.ProductID,
                StartDate = w.StartDate,
                EndDate = w.EndDate,
                WarrantyType = w.WarrantyType.ToString(),
                Terms = w.Terms,
                WarrantyStatus = status.ToString(),
                DaysRemaining = remaining > 0 ? remaining : 0,
                CreatedOn = w.CreatedOn,
                ModifiedOn = w.ModifiedOn,
                ProductName = w.Product?.ProductName ?? string.Empty,
                SerialNumber = w.Product?.SerialNumber ?? string.Empty,
                ImagePath = w.Product?.ImagePath,
                ModelName = w.Product?.ProductModel?.ModelName ?? string.Empty,
                BrandName = w.Product?.ProductModel?.Brand?.BrandName ?? string.Empty
            };
        }

        public static Warranty ToEntity(this CreateWarrantyDto dto) => new()
        {
            ProductID = dto.ProductID,
            StartDate = dto.StartDate.Date,
            EndDate = dto.EndDate.Date,
            WarrantyType = dto.WarrantyType,
            Terms = dto.Terms?.Trim()
        };

        public static UpdateWarrantyDto ToUpdateDto(this Warranty w) => new()
        {
            Id = w.Id,
            ProductID = w.ProductID,
            StartDate = w.StartDate,
            EndDate = w.EndDate,
            WarrantyType = w.WarrantyType,
            Terms = w.Terms
        };

        public static void UpdateEntity(this UpdateWarrantyDto dto, Warranty w)
        {
            w.ProductID = dto.ProductID;
            w.StartDate = dto.StartDate.Date;
            w.EndDate = dto.EndDate.Date;
            w.WarrantyType = dto.WarrantyType;
            w.Terms = dto.Terms?.Trim();
        }
    }
}
