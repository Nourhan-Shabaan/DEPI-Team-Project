using Microsoft.AspNetCore.Mvc.Rendering;

namespace WarrantyOS.ViewModels.DocumentViewModels
{
    public class DocumentRowViewModel
    {
        public int Id { get; set; }
        public int ProductId { get; set; }
        public string ProductName { get; set; } = string.Empty;
        public string DocumentType { get; set; } = string.Empty;
        public string FileName { get; set; } = string.Empty;
        public DateTime? UploadedOn { get; set; }
        public string Extension => Path.GetExtension(FileName).TrimStart('.').ToUpperInvariant();
        public bool IsPdf => Extension == "PDF";
    }

    public class DocumentsPageViewModel
    {
        public IEnumerable<SelectListItem> Products { get; set; } = new List<SelectListItem>();
        public List<DocumentRowViewModel> Certificates { get; set; } = new();
        public List<DocumentRowViewModel> Invoices { get; set; } = new();
        public int Total => Certificates.Count + Invoices.Count;
    }
}
