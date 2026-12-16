using System.ComponentModel.DataAnnotations;

namespace WarrantyOS.ViewModels.BrandViewModels
{
    //for edit,create
    public class BrandFormViewModel
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Brand name is required")]
        [StringLength(100, ErrorMessage = "Max 100 characters")]
        [Display(Name = "Brand Name")]
        public string BrandName { get; set; } = string.Empty;

        [StringLength(500, ErrorMessage = "Max 500 characters")]
        public string? Description { get; set; }
    }
}
