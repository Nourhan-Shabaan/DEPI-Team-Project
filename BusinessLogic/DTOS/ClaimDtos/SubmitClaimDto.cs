using System.ComponentModel.DataAnnotations;
using DataAccess.Enums;
namespace BusinessLogic.DTOS.ClaimDtos;
public class SubmitClaimDto
{
    [Range(1, int.MaxValue)]
    public int ProductID { get; set; }

    [Range(1, int.MaxValue)]
    public int UserID { get; set; }

    [Required]
    [StringLength(2000)]
    public string ProblemDescription { get; set; } = string.Empty;

    public Priority Priority { get; set; } = Priority.Medium;
}