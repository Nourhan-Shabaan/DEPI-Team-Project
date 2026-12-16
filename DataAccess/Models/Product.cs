using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using DataAccess.Models.Shared;
using UserAdministration.DataAccess.Models;

namespace DataAccess.Models
{
    public class Product : BaseEntity
    {
        public string Name { get; set; } = string.Empty;
        public string SerialNumber { get; set; } = string.Empty;
        public DateTime PurchaseDate { get; set; }
        public string? ImagePath { get; set; }

        // صاحب المنتج الحالي (مرتبط بجدول Users من UserAdministration)
        public int CurrentOwnerId { get; set; }
        public ApplicationUser CurrentOwner { get; set; } = null!;

        public int ProductModelId { get; set; }
        public ProductModel ProductModel { get; set; } = null!;
        public ProductPassport? Passport { get; set; }
        public ICollection<Document> Documents { get; set; } = new HashSet<Document>();
        public ICollection<Warranty> Warranties { get; set; } = new HashSet<Warranty>();

        // Compatibility bridge for Warranty module without altering WarrantyFactory/WarrantyService
        [NotMapped]
        public string ProductName
        {
            get => Name;
            set => Name = value;
        }
    }
}
