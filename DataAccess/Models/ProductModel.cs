using DataAccess.Models.Shared;

namespace DataAccess.Models
{
    public class ProductModel : BaseEntity
    {
        public string ModelName { get; set; } = string.Empty;
        public string? Description { get; set; }
        public string Category { get; set; } = string.Empty;


        #region Brand -> ProductModel [Relation]
        public int BrandID { get; set; }
        public Brand Brand { get; set; } = null!;
        #endregion

        #region ProductModal->Product
        public ICollection<Product> Products { get; set; } = new List<Product>(); 
        #endregion


    }
}
