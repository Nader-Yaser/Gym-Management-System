using System;
using System.ComponentModel.DataAnnotations;

namespace GymManagement.ViewModels.Trainers;

public class TrainerEditViewModel
{
    public int Id { get; set; }

    [Required]
    [MaxLength(100)]
    [Display(Name = "Full Name")]
    public string FullName { get; set; } = string.Empty;

    public string? Specialization { get; set; }

    public string? Phone { get; set; }

    [Required]
    [EmailAddress]
    public string Email { get; set; } = string.Empty;

    [Range(0, 999999)]
    [DataType(DataType.Currency)]
    public decimal Salary { get; set; }

    [DataType(DataType.Date)]
    [Display(Name = "Hire Date")]
    public DateTime HireDate { get; set; }

    [Display(Name = "Available")]
    public bool IsAvailable { get; set; }
}
