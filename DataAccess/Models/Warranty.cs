namespace DataAccess.Models
{
    public class Warranty : BaseEntity
    {
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public WarrantyType WarrantyType { get; set; }
        public string? Terms { get; set; }

        
        #region Warranty -> Product
        public int ProductID { get; set; }
        public Product Product { get; set; } = null!; 
        #endregion
    }
}
