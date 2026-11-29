namespace DataAccess.Models
{
    public class Brand : BaseEntity
    {
        public string BrandName { get; set; } = string.Empty;
        public string? Description { get; set; }
        public ICollection<ProductModel> ProductModels { get; set; } = new HashSet<ProductModel>();
    }
}
