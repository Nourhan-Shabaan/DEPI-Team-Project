namespace WarrantyOS.ViewModels.ProductViewModels
{
    public class QrCodePageViewModel
    {
        public List<ProductViewModel> Products { get; set; } = new();

        // المنتج المختار (null لو المستخدم معندوش منتجات)
        public int? SelectedId { get; set; }
        public string Name { get; set; } = string.Empty;
        public string BrandName { get; set; } = string.Empty;
        public string ModelName { get; set; } = string.Empty;
        public string Category { get; set; } = string.Empty;
        public string SerialNumber { get; set; } = string.Empty;
        public string? PublicToken { get; set; }
        public string PublicUrl { get; set; } = string.Empty;
        public string Checksum { get; set; } = string.Empty;
        public string PassportCode { get; set; } = string.Empty;
        public string? ImageUrl { get; set; }
        public DateTime? RegisteredOn { get; set; }
    }
}
