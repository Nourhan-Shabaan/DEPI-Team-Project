namespace BusinessLogic.DTOS.BrandDtos
{
    public class BrandDetailsDto
    {
        public int Id { get; set; }
        public string BrandName { get; set; } = string.Empty;
        public string? Description { get; set; }
        public DateTime? CreatedOn { get; set; }
        public DateTime? ModifiedOn { get; set; }

        public List<ProductModelSummaryDto> ProductModels { get; set; } = new();
    }
}
