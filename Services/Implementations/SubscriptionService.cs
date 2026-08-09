using GymManagement.Data;
using GymManagement.Entities;
using GymManagement.Entities.Enums;
using GymManagement.Services.Interfaces;
using GymManagement.ViewModels.Subscriptions;
using Microsoft.EntityFrameworkCore;

namespace GymManagement.Services.Implementations;

public class SubscriptionService : ISubscriptionService
{
    private readonly ApplicationDbContext _context;

    public SubscriptionService(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<SubscriptionListViewModel>> GetAllAsync()
    {
        var subs = await _context.Subscriptions
            .Include(s => s.Member)
            .Include(s => s.MembershipPlan)
            .Include(s => s.Trainer)
            .OrderByDescending(s => s.StartDate)
            .ToListAsync();

        return subs.Select(s => new SubscriptionListViewModel
        {
            Id = s.Id,
            MemberName = s.Member != null ? $"{s.Member.FirstName} {s.Member.LastName}" : "N/A",
            PlanName = s.MembershipPlan?.Name ?? "N/A",
            TrainerName = s.Trainer?.FullName,
            StartDate = s.StartDate,
            EndDate = s.EndDate,
            PricePaid = s.PricePaid,
            Status = s.Status.ToString(),
            PaymentMethod = s.PaymentMethod
        });
    }

    public async Task<SubscriptionDetailsViewModel?> GetByIdAsync(int id)
    {
        var sub = await _context.Subscriptions
            .Include(s => s.Member)
            .Include(s => s.MembershipPlan)
            .Include(s => s.Trainer)
            .FirstOrDefaultAsync(s => s.Id == id);

        if (sub == null) return null;

        return new SubscriptionDetailsViewModel
        {
            Id = sub.Id,
            MemberName = sub.Member != null ? $"{sub.Member.FirstName} {sub.Member.LastName}" : "N/A",
            MemberEmail = sub.Member?.Email ?? "N/A",
            PlanName = sub.MembershipPlan?.Name ?? "N/A",
            PlanPrice = sub.MembershipPlan?.Price ?? 0,
            TrainerName = sub.Trainer?.FullName,
            StartDate = sub.StartDate,
            EndDate = sub.EndDate,
            PricePaid = sub.PricePaid,
            Status = sub.Status.ToString(),
            PaymentMethod = sub.PaymentMethod,
            DurationInDays = sub.MembershipPlan?.DurationInDays ?? 0
        };
    }

    public async Task<(bool Success, string Message)> CreateAsync(SubscriptionCreateViewModel model)
    {
        var member = await _context.Members.FindAsync(model.MemberId);
        if (member == null) return (false, "Member not found.");

        var plan = await _context.MembershipPlans.FindAsync(model.MembershipPlanId);
        if (plan == null) return (false, "Membership plan not found.");

        var endDate = model.StartDate.AddDays(plan.DurationInDays);

        // Check for overlapping active subscriptions
        var hasOverlap = await _context.Subscriptions.AnyAsync(s =>
            s.MemberId == model.MemberId &&
            s.Status == SubscriptionStatus.Active &&
            s.StartDate < endDate && s.EndDate > model.StartDate);

        if (hasOverlap)
        {
            return (false, "Member already has an active subscription in this date range.");
        }

        var subscription = new Subscription
        {
            MemberId = model.MemberId,
            MembershipPlanId = model.MembershipPlanId,
            TrainerId = model.TrainerId,
            StartDate = model.StartDate,
            EndDate = endDate,
            PricePaid = plan.Price,
            Status = SubscriptionStatus.Active,
            PaymentMethod = model.PaymentMethod
        };

        _context.Subscriptions.Add(subscription);
        await _context.SaveChangesAsync();

        return (true, "Subscription created successfully.");
    }

    public async Task<bool> CancelAsync(int id)
    {
        var sub = await _context.Subscriptions.FindAsync(id);
        if (sub == null) return false;

        sub.Status = SubscriptionStatus.Cancelled;
        await _context.SaveChangesAsync();
        return true;
    }

    public async Task UpdateExpiredSubscriptionsAsync()
    {
        var now = DateTime.UtcNow;
        var expired = await _context.Subscriptions
            .Where(s => s.Status == SubscriptionStatus.Active && s.EndDate < now)
            .ToListAsync();

        foreach (var sub in expired)
        {
            sub.Status = SubscriptionStatus.Expired;
        }

        if (expired.Any())
        {
            await _context.SaveChangesAsync();
        }
    }

    public async Task<IEnumerable<SubscriptionListViewModel>> GetExpiringSubscriptionsAsync(int days = 7)
    {
        var now = DateTime.UtcNow;
        var threshold = now.AddDays(days);

        var subs = await _context.Subscriptions
            .Include(s => s.Member)
            .Include(s => s.MembershipPlan)
            .Include(s => s.Trainer)
            .Where(s => s.Status == SubscriptionStatus.Active && s.EndDate >= now && s.EndDate <= threshold)
            .ToListAsync();

        return subs.Select(s => new SubscriptionListViewModel
        {
            Id = s.Id,
            MemberName = s.Member != null ? $"{s.Member.FirstName} {s.Member.LastName}" : "N/A",
            PlanName = s.MembershipPlan?.Name ?? "N/A",
            TrainerName = s.Trainer?.FullName,
            StartDate = s.StartDate,
            EndDate = s.EndDate,
            PricePaid = s.PricePaid,
            Status = s.Status.ToString(),
            PaymentMethod = s.PaymentMethod
        });
    }
}
