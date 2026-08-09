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
}
