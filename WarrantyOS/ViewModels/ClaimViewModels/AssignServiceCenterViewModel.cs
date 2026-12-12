using Microsoft.AspNetCore.Mvc.Rendering;
using System.ComponentModel.DataAnnotations;

namespace WarrantyOS.ViewModels.ClaimViewModels;

public class AssignServiceCenterViewModel
{
    public int ClaimId { get; set; }

    public ClaimViewModel? Claim { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "Please select a service center")]
    [Display(Name = "Service Center")]
    public int ServiceCenterID { get; set; }

    public IEnumerable<SelectListItem> ServiceCenters { get; set; } = new List<SelectListItem>();
}