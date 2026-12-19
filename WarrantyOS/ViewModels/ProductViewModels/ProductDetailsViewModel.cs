using WarrantyOS.ViewModels.DocumentViewModels;
namespace WarrantyOS.ViewModels.ProductViewModels
{
    public class ProductDetailsViewModel
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string SerialNumber { get; set; } = string.Empty;
        public DateTime PurchaseDate { get; set; }
        public string BrandName { get; set; } = string.Empty;
        public string ModelName { get; set; } = string.Empty;
        public string Category { get; set; } = string.Empty;
        public string? PublicToken { get; set; }
        public string? ImageUrl { get; set; }
        public int DocumentsCount { get; set; }
        public DateTime? CreatedOn { get; set; }
        public DateTime? ModifiedOn { get; set; }
        public List<DocumentViewModel> Documents { get; set; } = new();

    }
}