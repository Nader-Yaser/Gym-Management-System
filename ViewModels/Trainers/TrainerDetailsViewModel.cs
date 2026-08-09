using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using GymManagement.ViewModels.Members;

namespace GymManagement.ViewModels.Trainers;

public class TrainerDetailsViewModel
{
    public int Id { get; set; }

    [Display(Name = "Full Name")]
    public string FullName { get; set; } = string.Empty;

    public string? Specialization { get; set; }

    public string? Phone { get; set; }

    public string Email { get; set; } = string.Empty;

    [DataType(DataType.Currency)]
    public decimal Salary { get; set; }

    [DataType(DataType.Date)]
    [Display(Name = "Hire Date")]
    public DateTime HireDate { get; set; }

    [Display(Name = "Available")]
    public bool IsAvailable { get; set; }

    [Display(Name = "Assigned Members")]
    public List<MemberListViewModel> AssignedMembers { get; set; } = new();
}
