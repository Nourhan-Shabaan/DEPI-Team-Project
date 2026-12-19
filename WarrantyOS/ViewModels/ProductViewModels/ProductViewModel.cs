namespace WarrantyOS.ViewModels.ProductViewModels
{
    public class ProductViewModel
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string SerialNumber { get; set; } = string.Empty;
        public DateTime PurchaseDate { get; set; }
        public string BrandName { get; set; } = string.Empty;
        public string ModelName { get; set; } = string.Empty;

        // صورة المنتج + حالة الضمان (للكروت)
        public string? ImageUrl { get; set; }
        public DateTime? CoverageEnd { get; set; }
        public string CoverageState { get; set; } = "None"; // Active / Expiring / Expired / Upcoming / None
    }
}
