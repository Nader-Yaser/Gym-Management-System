using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace GymManagement.ViewModels.TrainerPortal;

public class TrainerDashboardViewModel
{
    // Profile Info
    public int TrainerId { get; set; }

    [Display(Name = "Full Name")]
    public string FullName { get; set; } = string.Empty;

    public string Email { get; set; } = string.Empty;

    public string? Phone { get; set; }

    public string? Specialization { get; set; }

    [DataType(DataType.Currency)]
    public decimal Salary { get; set; }

    [Display(Name = "Hire Date")]
    public DateTime HireDate { get; set; }

    [Display(Name = "Available")]
    public bool IsAvailable { get; set; }

    // Stats
    public int ActiveMemberCount { get; set; }
    public int TotalAssignedEver { get; set; }

    // Assigned Members
    public List<AssignedMemberViewModel> AssignedMembers { get; set; } = new();
}

public class AssignedMemberViewModel
{
    public string MemberName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string? PhoneNumber { get; set; }
    public string PlanName { get; set; } = string.Empty;
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    public string Status { get; set; } = string.Empty;
}

public class TrainerEditProfileViewModel
{
    public int Id { get; set; }

    [Required]
    [MaxLength(100)]
    [Display(Name = "Full Name")]
    public string FullName { get; set; } = string.Empty;

    [Display(Name = "Phone")]
    [MaxLength(20)]
    public string? Phone { get; set; }

    [Display(Name = "Specialization")]
    [MaxLength(100)]
    public string? Specialization { get; set; }
}
