namespace BusinessLogic.DTOS.ProductDtos
{
    // بيانات محدودة بس، من غير مالك أو مستندات
    public class PublicProductDto
    {
        public string Name { get; set; } = string.Empty;
        public string BrandName { get; set; } = string.Empty;
        public string ModelName { get; set; } = string.Empty;
        public string Category { get; set; } = string.Empty;
        public string MaskedSerial { get; set; } = string.Empty;
        public DateTime? RegisteredOn { get; set; }
    }
}