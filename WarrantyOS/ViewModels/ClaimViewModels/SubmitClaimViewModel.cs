using DataAccess.Enums;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.ComponentModel.DataAnnotations;

namespace WarrantyOS.ViewModels.ClaimViewModels;

public class SubmitClaimViewModel
{
    [Range(1, int.MaxValue, ErrorMessage = "Please select a product")]
    [Display(Name = "Product")]
    public int ProductID { get; set; }

    [Required(ErrorMessage = "Please describe the problem")]
    [StringLength(2000, ErrorMessage = "Max 2000 characters")]
    [Display(Name = "Problem Description")]
    public string ProblemDescription { get; set; } = string.Empty;

    public Priority Priority { get; set; } = Priority.Medium;

    public IEnumerable<SelectListItem> Products { get; set; } = new List<SelectListItem>();
}