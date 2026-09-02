using System;
using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;

namespace GymManagement.ViewModels.Trainers;

public class TrainerCreateViewModel
{
    [Required]
    [MaxLength(100)]
    [Display(Name = "Full Name")]
    public string FullName { get; set; } = string.Empty;

    public string? Specialization { get; set; }

    public string? Phone { get; set; }

    [Required]
    [EmailAddress]
    [Remote(action: "CheckEmail", controller: "Trainers", ErrorMessage = "This email address is already registered.")]
    public string Email { get; set; } = string.Empty;

    [Range(0, 999999)]
    [DataType(DataType.Currency)]
    public decimal Salary { get; set; }

    [DataType(DataType.Date)]
    [Display(Name = "Hire Date")]
    public DateTime HireDate { get; set; }
}
