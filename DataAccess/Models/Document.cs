using System;
using System.Collections.Generic;
using System.Text;

using DataAccess.Models.Shared;

namespace DataAccess.Models
{
    public class Document : BaseEntity
    {
        public string DocumentType { get; set; } = string.Empty;   // Invoice / WarrantyCertificate
        public string FileName { get; set; } = string.Empty;       // الاسم الأصلي للملف
        public string StoredFileName { get; set; } = string.Empty; // الاسم العشوائي على القرص

        public int ProductId { get; set; }
        public Product Product { get; set; } = null!;
    }
}
