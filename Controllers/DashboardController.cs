using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using GymManagement.Services.Interfaces;
using System.Threading.Tasks;

namespace GymManagement.Controllers
{
    [Authorize(Roles = "Admin")]
    public class DashboardController : Controller
    {
        private readonly IDashboardService _dashboardService;
        private readonly ISubscriptionService _subscriptionService;

        public DashboardController(IDashboardService dashboardService, ISubscriptionService subscriptionService)
        {
            _dashboardService = dashboardService;
            _subscriptionService = subscriptionService;
        }

        public async Task<IActionResult> Index()
        {
            await _subscriptionService.UpdateExpiredSubscriptionsAsync();
            var data = await _dashboardService.GetDashboardDataAsync();
            return View(data);
        }
    }
}
