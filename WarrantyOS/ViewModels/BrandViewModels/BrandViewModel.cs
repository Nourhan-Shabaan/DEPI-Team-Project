namespace WarrantyOS.ViewModels.BrandViewModels
{
    //for index
    public class BrandViewModel
    {
        public int Id { get; set; }
        public string BrandName { get; set; } = string.Empty;
        public string? Description { get; set; }
        public int ModelsCount { get; set; }
    }
}
