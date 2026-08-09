using System.ComponentModel.DataAnnotations;

namespace GymManagement.Entities;

public class MembershipPlan
{
    [Key]
    public int Id { get; set; }

    [Required]
    [MaxLength(100)]
    public string Name { get; set; } = string.Empty;

    [Required]
    [DataType(DataType.Currency)]
    public decimal Price { get; set; }

    [Required]
    [Display(Name = "Duration (in days)")]
    public int DurationInDays { get; set; }

    [MaxLength(500)]
    public string? Description { get; set; }

    [Display(Name = "Is Active")]
    public bool IsActive { get; set; } = true;

    public virtual ICollection<Subscription> Subscriptions { get; set; } = new List<Subscription>();
}
