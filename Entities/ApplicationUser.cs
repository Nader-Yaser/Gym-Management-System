using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;

namespace GymManagement.Entities;

public class ApplicationUser : IdentityUser
{
    [MaxLength(50)]
    [Display(Name = "First Name")]
    public string? FirstName { get; set; }

    [MaxLength(50)]
    [Display(Name = "Last Name")]
    public string? LastName { get; set; }

    // Navigation properties for direct entity linking
    public int? MemberId { get; set; }
    public virtual Member? Member { get; set; }

    public int? TrainerId { get; set; }
    public virtual Trainer? Trainer { get; set; }
}
