using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using GymManagement.Data;
using GymManagement.Entities;
using GymManagement.Entities.Enums;
using GymManagement.ViewModels.TrainerPortal;

namespace GymManagement.Controllers;

[Authorize(Roles = "Trainer")]
public class TrainerPortalController : Controller
{
    private readonly ApplicationDbContext _context;
    private readonly UserManager<ApplicationUser> _userManager;

    public TrainerPortalController(
        ApplicationDbContext context,
        UserManager<ApplicationUser> userManager)
    {
        _context = context;
        _userManager = userManager;
    }

    public async Task<IActionResult> Index()
    {
        var trainer = await GetCurrentTrainerAsync();
        if (trainer == null)
        {
            return View("~/Views/Shared/NoProfile.cshtml", "Trainer");
        }

        var subscriptions = await _context.Subscriptions
            .Include(s => s.Member)
            .Include(s => s.MembershipPlan)
            .Where(s => s.TrainerId == trainer.Id)
            .OrderByDescending(s => s.StartDate)
            .ToListAsync();

        var model = new TrainerDashboardViewModel
        {
            TrainerId = trainer.Id,
            FullName = trainer.FullName,
            Email = trainer.Email,
            Phone = trainer.Phone,
            Specialization = trainer.Specialization,
            Salary = trainer.Salary,
            HireDate = trainer.HireDate,
            IsAvailable = trainer.IsAvailable,
            ActiveMemberCount = subscriptions.Count(s => s.Status == SubscriptionStatus.Active),
            TotalAssignedEver = subscriptions.Select(s => s.MemberId).Distinct().Count(),
            AssignedMembers = subscriptions
                .Where(s => s.Status == SubscriptionStatus.Active && s.Member != null)
                .Select(s => new AssignedMemberViewModel
                {
                    MemberName = $"{s.Member!.FirstName} {s.Member.LastName}",
                    Email = s.Member.Email,
                    PhoneNumber = s.Member.PhoneNumber,
                    PlanName = s.MembershipPlan?.Name ?? "N/A",
                    StartDate = s.StartDate,
                    EndDate = s.EndDate,
                    Status = s.Status.ToString()
                }).ToList()
        };

        return View(model);
    }

    [HttpGet]
    public async Task<IActionResult> EditProfile()
    {
        var trainer = await GetCurrentTrainerAsync();
        if (trainer == null)
        {
            return View("~/Views/Shared/NoProfile.cshtml", "Trainer");
        }

        var model = new TrainerEditProfileViewModel
        {
            Id = trainer.Id,
            FullName = trainer.FullName,
            Phone = trainer.Phone,
            Specialization = trainer.Specialization
        };

        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> EditProfile(TrainerEditProfileViewModel model)
    {
        if (!ModelState.IsValid) return View(model);

        var trainer = await _context.Trainers.FindAsync(model.Id);
        if (trainer == null) return NotFound();

        trainer.FullName = model.FullName;
        trainer.Phone = model.Phone;
        trainer.Specialization = model.Specialization;

        _context.Trainers.Update(trainer);
        await _context.SaveChangesAsync();

        TempData["Success"] = "Profile updated successfully!";
        return RedirectToAction(nameof(Index));
    }

    private async Task<Trainer?> GetCurrentTrainerAsync()
    {
        var user = await _userManager.GetUserAsync(User);
        if (user == null) return null;

        // First try by FK (ApplicationUserId), then fallback to email
        var trainer = await _context.Trainers
            .FirstOrDefaultAsync(t => t.ApplicationUserId == user.Id);

        if (trainer == null)
        {
            // Fallback: try email match (for legacy data before FK was added)
            trainer = await _context.Trainers
                .FirstOrDefaultAsync(t => t.Email == user.Email);

            // If found by email, fix the FK link
            if (trainer != null && string.IsNullOrEmpty(trainer.ApplicationUserId))
            {
                trainer.ApplicationUserId = user.Id;
                user.TrainerId = trainer.Id;
                _context.Trainers.Update(trainer);
                await _context.SaveChangesAsync();
                await _userManager.UpdateAsync(user);
            }
        }

        return trainer;
    }
}
