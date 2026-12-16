using System.ComponentModel.DataAnnotations;

namespace FitnessCenterWeb.ViewModels;

public class MemberFormViewModel
{
    [Range(1, int.MaxValue,
        ErrorMessage = "ID must be greater than 0.")]
    [Display(Name = "Member Code")]
    public int Id { get; set; }

    [Required(ErrorMessage = "Name is required.")]
    [StringLength(100)]
    [Display(Name = "Full Name")]
    public string Name { get; set; } = string.Empty;

    [Required]
    [RegularExpression("Basic|Standard|VIP",
        ErrorMessage = "Invalid membership plan.")]
    [Display(Name = "Membership Plan")]
    public string PlanType { get; set; } = "Basic";

    [Range(1, int.MaxValue,
        ErrorMessage = "Duration must be at least 1 month.")]
    [Display(Name = "Duration (months)")]
    public int Months { get; set; } = 1;
}