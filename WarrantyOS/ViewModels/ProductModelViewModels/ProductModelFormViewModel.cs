using Microsoft.AspNetCore.Mvc.Rendering;
using System.ComponentModel.DataAnnotations;
namespace WarrantyOS.ViewModels.ProductModelViewModels
{
    //create,edit
    public class ProductModelFormViewModel
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Model name is required")]
        [StringLength(100, ErrorMessage = "Max 100 characters")]
        [Display(Name = "Model Name")]
        public string ModelName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Category is required")]
        [StringLength(100, ErrorMessage = "Max 100 characters")]
        public string Category { get; set; } = string.Empty;

        [StringLength(500, ErrorMessage = "Max 500 characters")]
        public string? Description { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "Please select a brand")]
        [Display(Name = "Brand")]
        public int BrandID { get; set; }

        // Drp dw
        public IEnumerable<SelectListItem> Brands { get; set; } = new List<SelectListItem>();
    }
}
