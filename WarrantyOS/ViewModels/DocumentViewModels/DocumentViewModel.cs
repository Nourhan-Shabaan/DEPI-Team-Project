namespace WarrantyOS.ViewModels.DocumentViewModels
{
    public class DocumentViewModel
    {
        public int Id { get; set; }
        public string DocumentType { get; set; } = string.Empty;
        public string FileName { get; set; } = string.Empty;
        public DateTime? UploadedOn { get; set; }
    }
}