namespace WarrantyOS.ViewModels.BrandViewModels
{
    public class BrandDetailsViewModel
    {
        public int Id { get; set; }
        public string BrandName { get; set; } = string.Empty;
        public string? Description { get; set; }
        public DateTime? CreatedOn { get; set; }
        public DateTime? ModifiedOn { get; set; }
        public List<ModelItemViewModel> ProductModels { get; set; } = new();
    }

    public class ModelItemViewModel
    {
        public int Id { get; set; }
        public string ModelName { get; set; } = string.Empty;
        public string Category { get; set; } = string.Empty;
    }
}
