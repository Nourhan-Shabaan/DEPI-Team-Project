namespace BusinessLogic.DTOS.ProductModelDtos
{
    public class ProductModelDto
    {
        public int Id { get; set; }
        public string ModelName { get; set; } = string.Empty;
        public string? Description { get; set; }
        public string Category { get; set; } = string.Empty;
        public int BrandID { get; set; }
        public string BrandName { get; set; } = string.Empty;
        public DateTime? CreatedOn { get; set; }
        public DateTime? ModifiedOn { get; set; }
    }
}
