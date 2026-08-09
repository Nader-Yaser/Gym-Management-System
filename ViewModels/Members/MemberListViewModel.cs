using System;
using System.ComponentModel.DataAnnotations;

namespace GymManagement.ViewModels.Members;

public class MemberListViewModel
{
    public int Id { get; set; }

    [Display(Name = "Full Name")]
    public string FullName { get; set; } = string.Empty;

    public string Email { get; set; } = string.Empty;

    [Display(Name = "Phone Number")]
    public string? PhoneNumber { get; set; }

    [Display(Name = "Join Date")]
    [DataType(DataType.Date)]
    public DateTime JoinDate { get; set; }

    [Display(Name = "Active")]
    public bool IsActive { get; set; }

    [Display(Name = "Active Subscriptions")]
    public int ActiveSubscriptionCount { get; set; }
}
