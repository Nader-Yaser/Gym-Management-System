using System;
using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace GymManagement.ViewModels.Subscriptions;

public class SubscriptionCreateViewModel
{
    [Required]
    [Display(Name = "Member")]
    public int MemberId { get; set; }

    [Required]
    [Display(Name = "Membership Plan")]
    public int MembershipPlanId { get; set; }

    [Display(Name = "Trainer")]
    public int? TrainerId { get; set; }

    [Required]
    [DataType(DataType.Date)]
    [Display(Name = "Start Date")]
    public DateTime StartDate { get; set; } = DateTime.Today;

    [Required]
    [Display(Name = "Payment Method")]
    public string PaymentMethod { get; set; } = string.Empty;

    public SelectList? Members { get; set; }
    public SelectList? MembershipPlans { get; set; }
    public SelectList? Trainers { get; set; }
}
