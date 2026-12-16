using System.ComponentModel.DataAnnotations;

namespace FitnessCenterWeb.ViewModels;

public class BookingViewModel
{
    [Range(1, int.MaxValue)]
    public int ClassId { get; set; }

    [Range(1, int.MaxValue,
        ErrorMessage = "Please select a member.")]
    [Display(Name = "Member")]
    public int MemberId { get; set; }
}