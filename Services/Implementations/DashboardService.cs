using GymManagement.Data;
using GymManagement.Entities.Enums;
using GymManagement.Services.Interfaces;
using GymManagement.ViewModels.Dashboard;
using GymManagement.ViewModels.Subscriptions;
using Microsoft.EntityFrameworkCore;

namespace GymManagement.Services.Implementations;

public class DashboardService : IDashboardService
{
    private readonly ApplicationDbContext _context;
    private readonly ISubscriptionService _subscriptionService;

    public DashboardService(ApplicationDbContext context, ISubscriptionService subscriptionService)
    {
        _context = context;
        _subscriptionService = subscriptionService;
    }

    public async Task<DashboardViewModel> GetDashboardDataAsync()
    {
        var now = DateTime.UtcNow;
        var currentMonth = now.Month;
        var currentYear = now.Year;
        var expiringDate = now.AddDays(7);

        var totalActiveMembers = await _context.Members.CountAsync(m => m.IsActive);

        var totalTrainers = await _context.Trainers.CountAsync();

        var activeSubscriptions = await _context.Subscriptions
            .CountAsync(s => s.Status == SubscriptionStatus.Active);

        var expiringSubscriptions = await _context.Subscriptions
            .CountAsync(s => s.Status == SubscriptionStatus.Active && s.EndDate >= now && s.EndDate <= expiringDate);

        var monthlyRevenue = await _context.Subscriptions
            .Where(s => s.Status != SubscriptionStatus.Cancelled && s.StartDate.Month == currentMonth && s.StartDate.Year == currentYear)
            .SumAsync(s => s.PricePaid);

        var totalRevenue = await _context.Subscriptions
            .Where(s => s.Status != SubscriptionStatus.Cancelled)
            .SumAsync(s => s.PricePaid);

        // Trainer distribution - materialize to list first, then group in memory
        var activeSubsWithTrainer = await _context.Subscriptions
            .Include(s => s.Trainer)
            .Where(s => s.Status == SubscriptionStatus.Active && s.TrainerId != null)
            .ToListAsync();

        var trainerDistribution = activeSubsWithTrainer
            .GroupBy(s => s.Trainer!.FullName)
            .ToDictionary(g => g.Key, g => g.Count());

        // Recent subscriptions
        var recentSubs = await _context.Subscriptions
            .Include(s => s.Member)
            .Include(s => s.MembershipPlan)
            .Include(s => s.Trainer)
            .OrderByDescending(s => s.StartDate)
            .Take(5)
            .ToListAsync();

        var recentSubscriptions = recentSubs.Select(s => new SubscriptionListViewModel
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
        }).ToList();

        var expiringList = (await _subscriptionService.GetExpiringSubscriptionsAsync(7)).ToList();

        return new DashboardViewModel
        {
            TotalActiveMembers = totalActiveMembers,
            TotalTrainers = totalTrainers,
            ActiveSubscriptions = activeSubscriptions,
            ExpiringSubscriptions = expiringSubscriptions,
            MonthlyRevenue = monthlyRevenue,
            TotalRevenue = totalRevenue,
            TrainerDistribution = trainerDistribution,
            RecentSubscriptions = recentSubscriptions,
            ExpiringSubscriptionsList = expiringList
        };
    }
}
