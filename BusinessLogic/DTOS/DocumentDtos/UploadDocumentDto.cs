namespace BusinessLogic.DTOS.DocumentDtos
{
    public class UploadDocumentDto
    {
        public int ProductId { get; set; }
        public string DocumentType { get; set; } = string.Empty; // Invoice / WarrantyCertificate
        public string FileName { get; set; } = string.Empty;
        public long Length { get; set; }
        public Stream Content { get; set; } = Stream.Null;
    }
}