using System.ComponentModel.DataAnnotations;

namespace BusinessLogic.DTOS.ProductModelDtos
{
    public class UpdateProductModelDto
    {
        public int Id { get; set; }

        [Required]
        [StringLength(100)]
        public string ModelName { get; set; } = string.Empty;

        [StringLength(500)]
        public string? Description { get; set; }

        [Required]
        [StringLength(100)]
        public string Category { get; set; } = string.Empty;

        [Range(1, int.MaxValue)]
        public int BrandID { get; set; }
    }
}
