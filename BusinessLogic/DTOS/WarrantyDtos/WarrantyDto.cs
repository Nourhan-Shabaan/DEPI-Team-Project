namespace BusinessLogic.DTOS.WarrantyDtos
{
    public class WarrantyDto
    {
        public int Id { get; set; }
        public int ProductID { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public string WarrantyType { get; set; } = string.Empty;
        public string? Terms { get; set; }

        // calculated
        public string WarrantyStatus { get; set; } = string.Empty;
        public int DaysRemaining { get; set; }

        public DateTime? CreatedOn { get; set; }
        public DateTime? ModifiedOn { get; set; }
        public string ProductName { get; set; } = string.Empty;
        public string SerialNumber { get; set; } = string.Empty;
        public string BrandName { get; set; } = string.Empty;
        public string ModelName { get; set; } = string.Empty;
        public string? ImagePath { get; set; }
    }
}
