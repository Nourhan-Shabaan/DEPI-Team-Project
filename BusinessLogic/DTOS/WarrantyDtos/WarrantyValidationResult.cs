namespace BusinessLogic.DTOS.WarrantyDtos
{
    public class WarrantyValidationResult
    {
        public bool IsValid { get; set; }
        public string Status { get; set; } = string.Empty;   // Active / Expired / NotStarted / NoWarranty
        public string Message { get; set; } = string.Empty;
        public int? WarrantyId { get; set; }
        public DateTime? EndDate { get; set; }
    }
}
