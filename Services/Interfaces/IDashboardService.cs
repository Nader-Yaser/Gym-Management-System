using GymManagement.ViewModels.Dashboard;

namespace GymManagement.Services.Interfaces;

public interface IDashboardService
{
    Task<DashboardViewModel> GetDashboardDataAsync();
}
