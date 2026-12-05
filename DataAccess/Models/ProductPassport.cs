using System;
using System.Collections.Generic;
using System.Text;

using DataAccess.Models.Shared;

namespace DataAccess.Models
{
    public class ProductPassport : BaseEntity
    {
        // رمز عشوائي يتحط في الـ QR بدل رقم المنتج
        public string PublicToken { get; set; } = Guid.NewGuid().ToString("N");

        public int ProductId { get; set; }
        public Product Product { get; set; } = null!;
    }
}
