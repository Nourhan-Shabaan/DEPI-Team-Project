using DataAccess.Enums;
using System.ComponentModel.DataAnnotations;
namespace BusinessLogic.DTOS.WarrantyDtos
{
    public class CreateWarrantyDto
    {
        [Range(1, int.MaxValue)]
        public int ProductID { get; set; }

        [Required]
        public DateTime StartDate { get; set; }

        [Required]
        public DateTime EndDate { get; set; }

        public WarrantyType WarrantyType { get; set; }

        [StringLength(2000)]
        public string? Terms { get; set; }
    }
}
