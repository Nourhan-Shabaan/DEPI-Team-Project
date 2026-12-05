namespace BusinessLogic.DTOS.DocumentDtos
{
    public class DocumentDto
    {
        public int Id { get; set; }
        public int ProductId { get; set; }
        public string DocumentType { get; set; } = string.Empty;
        public string FileName { get; set; } = string.Empty;
        public DateTime? UploadedOn { get; set; }
    }
}