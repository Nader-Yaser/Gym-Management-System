using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using GymManagement.Entities.Enums;

namespace GymManagement.Entities;

public class Subscription
{
    [Key]
    public int Id { get; set; }

    [Required]
    public int MemberId { get; set; }

    [Required]
    public int MembershipPlanId { get; set; }

    public int? TrainerId { get; set; }

    [Display(Name = "Start Date")]
    public DateTime StartDate { get; set; }

    [Display(Name = "End Date")]
    public DateTime EndDate { get; set; }

    [DataType(DataType.Currency)]
    [Display(Name = "Price Paid")]
    public decimal PricePaid { get; set; }

    public SubscriptionStatus Status { get; set; } = SubscriptionStatus.Pending;

    [MaxLength(50)]
    [Display(Name = "Payment Method")]
    public string? PaymentMethod { get; set; }

    [ForeignKey(nameof(MemberId))]
    public virtual Member? Member { get; set; }

    [ForeignKey(nameof(MembershipPlanId))]
    public virtual MembershipPlan? MembershipPlan { get; set; }

    [ForeignKey(nameof(TrainerId))]
    public virtual Trainer? Trainer { get; set; }
}
