using System.ComponentModel.DataAnnotations;

namespace FitnessCenterWeb.ViewModels;

public class FitnessClassFormViewModel
{
    [Range(1, int.MaxValue)]
    public int Id { get; set; }

    [Required(ErrorMessage = "Class name is required.")]
    [StringLength(100)]
    [Display(Name = "Class Name")]
    public string Name { get; set; } = string.Empty;

    [Range(1, int.MaxValue,
        ErrorMessage = "Please select a trainer.")]
    [Display(Name = "Trainer")]
    public int TrainerId { get; set; }

    [Range(1, int.MaxValue,
        ErrorMessage = "Capacity must be greater than 0.")]
    public int Capacity { get; set; } = 10;

    [Required]
    [Display(Name = "Start Time")]
    public DateTime StartTime { get; set; }
        = DateTime.Today.AddDays(1).AddHours(8);

    [Required]
    [Display(Name = "End Time")]
    public DateTime EndTime { get; set; }
        = DateTime.Today.AddDays(1).AddHours(9);
}