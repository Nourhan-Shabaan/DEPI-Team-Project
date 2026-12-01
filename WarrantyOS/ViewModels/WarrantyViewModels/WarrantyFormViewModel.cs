using DataAccess.Enums;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.ComponentModel.DataAnnotations;

namespace WarrantyOS.ViewModels.WarrantyViewModels
{
    public class WarrantyFormViewModel
    {
        public int Id { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "Please select a product")]
        [Display(Name = "Product")]
        public int ProductID { get; set; }

        [Required(ErrorMessage = "Start date is required")]
        [DataType(DataType.Date)]
        [Display(Name = "Start Date")]
        public DateTime StartDate { get; set; } = DateTime.Today;

        [Required(ErrorMessage = "End date is required")]
        [DataType(DataType.Date)]
        [Display(Name = "End Date")]
        public DateTime EndDate { get; set; } = DateTime.Today.AddYears(1);

        [Display(Name = "Warranty Type")]
        public WarrantyType WarrantyType { get; set; }

        [StringLength(2000, ErrorMessage = "Max 2000 characters")]
        public string? Terms { get; set; }

        public IEnumerable<SelectListItem> Products { get; set; } = new List<SelectListItem>();
    }
}