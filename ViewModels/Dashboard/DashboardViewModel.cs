using System.Collections.Generic;
using GymManagement.ViewModels.Subscriptions;

namespace GymManagement.ViewModels.Dashboard;

public class DashboardViewModel
{
    public int TotalActiveMembers { get; set; }
    public int TotalTrainers { get; set; }
    public int ActiveSubscriptions { get; set; }
    public int ExpiringSubscriptions { get; set; }
    public decimal MonthlyRevenue { get; set; }
    public decimal TotalRevenue { get; set; }

    public List<SubscriptionListViewModel> RecentSubscriptions { get; set; } = new();
    public List<SubscriptionListViewModel> ExpiringSubscriptionsList { get; set; } = new();

    public Dictionary<string, int> TrainerDistribution { get; set; } = new();
}
