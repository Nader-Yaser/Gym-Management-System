using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using GymManagement.Data;
using GymManagement.Entities;
using GymManagement.Entities.Enums;
using GymManagement.ViewModels.MemberPortal;
using GymManagement.ViewModels.Subscriptions;
using GymManagement.Services.Interfaces;

namespace GymManagement.Controllers;

[Authorize(Roles = "Member")]
public class MemberPortalController : Controller
{
    private readonly ApplicationDbContext _context;
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly IMembershipPlanService _planService;

    public MemberPortalController(
        ApplicationDbContext context,
        UserManager<ApplicationUser> userManager,
        IMembershipPlanService planService)
    {
        _context = context;
        _userManager = userManager;
        _planService = planService;
    }

    public async Task<IActionResult> Index()
    {
        var member = await GetCurrentMemberAsync();
        if (member == null)
        {
            return View("~/Views/Shared/NoProfile.cshtml", "Member");
        }

        var now = DateTime.UtcNow;

        var subscriptions = await _context.Subscriptions
            .Include(s => s.MembershipPlan)
            .Include(s => s.Trainer)
            .Where(s => s.MemberId == member.Id)
            .OrderByDescending(s => s.StartDate)
            .ToListAsync();

        var activeSub = subscriptions.FirstOrDefault(s => s.Status == SubscriptionStatus.Active);

        var model = new MemberDashboardViewModel
        {
            MemberId = member.Id,
            FirstName = member.FirstName,
            LastName = member.LastName,
            Email = member.Email,
            PhoneNumber = member.PhoneNumber,
            DateOfBirth = member.DateOfBirth,
            Gender = member.Gender,
            EmergencyContact = member.EmergencyContact,
            JoinDate = member.JoinDate,
            IsActive = member.IsActive,
            TotalSubscriptions = subscriptions.Count,
            DaysRemaining = activeSub != null ? Math.Max(0, (activeSub.EndDate - now).Days) : 0,
            ActiveSubscription = activeSub != null ? new SubscriptionListViewModel
            {
                Id = activeSub.Id,
                MemberName = $"{member.FirstName} {member.LastName}",
                PlanName = activeSub.MembershipPlan?.Name ?? "N/A",
                TrainerName = activeSub.Trainer?.FullName,
                StartDate = activeSub.StartDate,
                EndDate = activeSub.EndDate,
                PricePaid = activeSub.PricePaid,
                Status = activeSub.Status.ToString(),
                PaymentMethod = activeSub.PaymentMethod
            } : null,
            SubscriptionHistory = subscriptions.Select(s => new SubscriptionListViewModel
            {
                Id = s.Id,
                MemberName = $"{member.FirstName} {member.LastName}",
                PlanName = s.MembershipPlan?.Name ?? "N/A",
                TrainerName = s.Trainer?.FullName,
                StartDate = s.StartDate,
                EndDate = s.EndDate,
                PricePaid = s.PricePaid,
                Status = s.Status.ToString(),
                PaymentMethod = s.PaymentMethod
            }).ToList()
        };

        return View(model);
    }

    [HttpGet]
    public async Task<IActionResult> EditProfile()
    {
        var member = await GetCurrentMemberAsync();
        if (member == null)
        {
            return View("~/Views/Shared/NoProfile.cshtml", "Member");
        }

        var model = new MemberEditProfileViewModel
        {
            Id = member.Id,
            FirstName = member.FirstName,
            LastName = member.LastName,
            PhoneNumber = member.PhoneNumber,
            DateOfBirth = member.DateOfBirth,
            Gender = member.Gender,
            EmergencyContact = member.EmergencyContact
        };

        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> EditProfile(MemberEditProfileViewModel model)
    {
        if (!ModelState.IsValid) return View(model);

        var member = await _context.Members.FindAsync(model.Id);
        if (member == null) return NotFound();

        member.FirstName = model.FirstName;
        member.LastName = model.LastName;
        member.PhoneNumber = model.PhoneNumber;
        member.DateOfBirth = model.DateOfBirth ?? member.DateOfBirth;
        member.Gender = model.Gender;
        member.EmergencyContact = model.EmergencyContact;

        _context.Members.Update(member);
        await _context.SaveChangesAsync();

        TempData["Success"] = "Profile updated successfully!";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Plans()
    {
        var plans = await _planService.GetActivePlansAsync();
        return View(plans);
    }

    private async Task<Member?> GetCurrentMemberAsync()
    {
        var user = await _userManager.GetUserAsync(User);
        if (user == null) return null;

        // First try by FK (ApplicationUserId), then fallback to email
        var member = await _context.Members
            .FirstOrDefaultAsync(m => m.ApplicationUserId == user.Id);

        if (member == null)
        {
            // Fallback: try email match (for legacy data before FK was added)
            member = await _context.Members
                .FirstOrDefaultAsync(m => m.Email == user.Email);

            // If found by email, fix the FK link
            if (member != null && string.IsNullOrEmpty(member.ApplicationUserId))
            {
                member.ApplicationUserId = user.Id;
                user.MemberId = member.Id;
                _context.Members.Update(member);
                await _context.SaveChangesAsync();
                await _userManager.UpdateAsync(user);
            }
        }

        return member;
    }
}
