using System.ComponentModel.DataAnnotations;

namespace BusinessLogic.DTOS.BrandDtos
{
    public class CreateBrandDto
    {
        [Required(ErrorMessage = "Brand name is required")]
        [StringLength(100)]
        public string BrandName { get; set; } = string.Empty;

        [StringLength(500)]
        public string? Description { get; set; }
    }
}
