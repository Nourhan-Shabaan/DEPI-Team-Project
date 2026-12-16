using DataAccess.Enums;
namespace BusinessLogic.Helpers
{
    public static class WarrantyStatusCalculator
    {
        public static WarrantyStatus Calculate(DateTime startDate, DateTime endDate, DateTime? now = null)
        {
            var today = (now ?? DateTime.Now).Date;

            if (today < startDate.Date) return WarrantyStatus.NotStarted;
            if (today > endDate.Date) return WarrantyStatus.Expired;
            return WarrantyStatus.Active;
        }
    }
}
