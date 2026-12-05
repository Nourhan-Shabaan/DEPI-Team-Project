using System;
using System.Collections.Generic;
using System.Text;
using DataAccess.Models.Shared;

namespace DataAccess.Models
{
    public class Product : BaseEntity
    {
        public string Name { get; set; } = string.Empty;
        public string SerialNumber { get; set; } = string.Empty;
        public DateTime PurchaseDate { get; set; }

        // صاحب المنتج الحالي (هيتربط بجدول User لما الشخص الأول يجهزه)
        public int CurrentOwnerId { get; set; }

        public int ProductModelId { get; set; }
        public ProductModel ProductModel { get; set; } = null!;
        public ProductPassport? Passport { get; set; }
        public ICollection<Document> Documents { get; set; } = new HashSet<Document>();
    }
}
