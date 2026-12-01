namespace DataAccess.Models
{
    public class Product : BaseEntity
    {

        public string ProductName { get; set; } = string.Empty;
        public string SerialNumber { get; set; } = string.Empty;
        public string? ImagePath { get; set; }
        public int ProductModelID { get; set; }
        public ProductModel ProductModel { get; set; } = null!;
        public ICollection<Warranty> Warranties { get; set; } = new HashSet<Warranty>();

    }
}
