using System.ComponentModel.DataAnnotations;

namespace GymManagement.ViewModels.Trainers;

public class TrainerListViewModel
{
    public int Id { get; set; }

    [Display(Name = "Full Name")]
    public string FullName { get; set; } = string.Empty;

    public string? Specialization { get; set; }

    public string? Phone { get; set; }

    public string Email { get; set; } = string.Empty;

    [DataType(DataType.Currency)]
    public decimal Salary { get; set; }

    [Display(Name = "Available")]
    public bool IsAvailable { get; set; }

    [Display(Name = "Active Members")]
    public int ActiveMemberCount { get; set; }
}
