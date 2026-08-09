using GymManagement.ViewModels.Subscriptions;

namespace GymManagement.Services.Interfaces;

public interface ISubscriptionService
{
    Task<IEnumerable<SubscriptionListViewModel>> GetAllAsync();
    Task<SubscriptionDetailsViewModel?> GetByIdAsync(int id);
    Task<(bool Success, string Message)> CreateAsync(SubscriptionCreateViewModel model);
    Task<bool> CancelAsync(int id);
    Task UpdateExpiredSubscriptionsAsync();
    Task<IEnumerable<SubscriptionListViewModel>> GetExpiringSubscriptionsAsync(int days = 7);
}
