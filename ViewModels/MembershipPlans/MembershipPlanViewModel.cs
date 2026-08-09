using System.ComponentModel.DataAnnotations;

namespace GymManagement.ViewModels.MembershipPlans;

public class MembershipPlanViewModel
{
    public int Id { get; set; }

    [Required]
    [MaxLength(100)]
    public string Name { get; set; } = string.Empty;

    [Required]
    [Range(0, 999999)]
    [DataType(DataType.Currency)]
    public decimal Price { get; set; }

    [Required]
    [Range(1, 730)]
    [Display(Name = "Duration (in days)")]
    public int DurationInDays { get; set; }

    [MaxLength(500)]
    public string? Description { get; set; }

    [Display(Name = "Active")]
    public bool IsActive { get; set; }
}
