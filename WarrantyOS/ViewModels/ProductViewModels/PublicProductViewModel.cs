namespace WarrantyOS.ViewModels.ProductViewModels
{
    public class PublicProductViewModel
    {
        public string Name { get; set; } = string.Empty;
        public string BrandName { get; set; } = string.Empty;
        public string ModelName { get; set; } = string.Empty;
        public string Category { get; set; } = string.Empty;
        public string MaskedSerial { get; set; } = string.Empty;
        public DateTime? RegisteredOn { get; set; }
    }
}