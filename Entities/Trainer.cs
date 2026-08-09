using System.ComponentModel.DataAnnotations;

namespace GymManagement.Entities;

public class Trainer
{
    [Key]
    public int Id { get; set; }

    [Required]
    [MaxLength(100)]
    [Display(Name = "Full Name")]
    public string FullName { get; set; } = string.Empty;

    [MaxLength(100)]
    public string? Specialization { get; set; }

    [MaxLength(20)]
    [Phone]
    public string? Phone { get; set; }

    [Required]
    [MaxLength(100)]
    [EmailAddress]
    public string Email { get; set; } = string.Empty;

    [DataType(DataType.Currency)]
    public decimal Salary { get; set; }

    [Display(Name = "Hire Date")]
    public DateTime HireDate { get; set; }

    [Display(Name = "Is Available")]
    public bool IsAvailable { get; set; } = true;

    public virtual ICollection<Subscription> Subscriptions { get; set; } = new List<Subscription>();
}
