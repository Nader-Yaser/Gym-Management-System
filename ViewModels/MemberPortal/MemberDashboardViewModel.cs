using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using GymManagement.ViewModels.MembershipPlans;
using GymManagement.ViewModels.Subscriptions;

namespace GymManagement.ViewModels.MemberPortal;

public class MemberDashboardViewModel
{
    // Profile Info
    public int MemberId { get; set; }

    [Display(Name = "First Name")]
    public string FirstName { get; set; } = string.Empty;

    [Display(Name = "Last Name")]
    public string LastName { get; set; } = string.Empty;

    public string Email { get; set; } = string.Empty;

    [Display(Name = "Phone Number")]
    public string? PhoneNumber { get; set; }

    [Display(Name = "Date of Birth")]
    public DateTime? DateOfBirth { get; set; }

    public string? Gender { get; set; }

    [Display(Name = "Emergency Contact")]
    public string? EmergencyContact { get; set; }

    [Display(Name = "Member Since")]
    public DateTime JoinDate { get; set; }

    public bool IsActive { get; set; }

    // Subscription Info
    public SubscriptionListViewModel? ActiveSubscription { get; set; }
    public List<SubscriptionListViewModel> SubscriptionHistory { get; set; } = new();
    public int TotalSubscriptions { get; set; }
    public int DaysRemaining { get; set; }
}

public class MemberEditProfileViewModel
{
    public int Id { get; set; }

    [Required]
    [MaxLength(50)]
    [Display(Name = "First Name")]
    public string FirstName { get; set; } = string.Empty;

    [Required]
    [MaxLength(50)]
    [Display(Name = "Last Name")]
    public string LastName { get; set; } = string.Empty;

    [Display(Name = "Phone Number")]
    [MaxLength(20)]
    public string? PhoneNumber { get; set; }

    [DataType(DataType.Date)]
    [Display(Name = "Date of Birth")]
    public DateTime? DateOfBirth { get; set; }

    [Display(Name = "Gender")]
    public string? Gender { get; set; }

    [Display(Name = "Emergency Contact")]
    [MaxLength(100)]
    public string? EmergencyContact { get; set; }
}
