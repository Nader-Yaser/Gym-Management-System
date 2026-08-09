using System;
using System.ComponentModel.DataAnnotations;

namespace GymManagement.ViewModels.Subscriptions;

public class SubscriptionDetailsViewModel
{
    public int Id { get; set; }

    [Display(Name = "Member Name")]
    public string MemberName { get; set; } = string.Empty;

    [Display(Name = "Member Email")]
    public string MemberEmail { get; set; } = string.Empty;

    [Display(Name = "Plan Name")]
    public string PlanName { get; set; } = string.Empty;

    [Display(Name = "Plan Price")]
    [DataType(DataType.Currency)]
    public decimal PlanPrice { get; set; }

    [Display(Name = "Trainer Name")]
    public string? TrainerName { get; set; }

    [Display(Name = "Start Date")]
    [DataType(DataType.Date)]
    public DateTime StartDate { get; set; }

    [Display(Name = "End Date")]
    [DataType(DataType.Date)]
    public DateTime EndDate { get; set; }

    [Display(Name = "Price Paid")]
    [DataType(DataType.Currency)]
    public decimal PricePaid { get; set; }

    public string Status { get; set; } = string.Empty;

    [Display(Name = "Payment Method")]
    public string PaymentMethod { get; set; } = string.Empty;

    [Display(Name = "Duration (in days)")]
    public int DurationInDays { get; set; }
}
