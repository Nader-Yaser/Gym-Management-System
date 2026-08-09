using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using GymManagement.Services.Interfaces;
using GymManagement.ViewModels.Subscriptions;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace GymManagement.Controllers
{
    [Authorize(Roles = "Admin")]
    public class SubscriptionsController : Controller
    {
        private readonly ISubscriptionService _subscriptionService;
        private readonly IMemberService _memberService;
        private readonly ITrainerService _trainerService;
        private readonly IMembershipPlanService _membershipPlanService;

        public SubscriptionsController(
            ISubscriptionService subscriptionService,
            IMemberService memberService,
            ITrainerService trainerService,
            IMembershipPlanService membershipPlanService)
        {
            _subscriptionService = subscriptionService;
            _memberService = memberService;
            _trainerService = trainerService;
            _membershipPlanService = membershipPlanService;
        }

        public async Task<IActionResult> Index()
        {
            var subscriptions = await _subscriptionService.GetAllAsync();
            return View(subscriptions);
        }

        public async Task<IActionResult> Details(int id)
        {
            var subscription = await _subscriptionService.GetByIdAsync(id);
            if (subscription == null) return NotFound();
            return View(subscription);
        }

        [HttpGet]
        public async Task<IActionResult> Create()
        {
            var model = new SubscriptionCreateViewModel
            {
                StartDate = DateTime.Today
            };
            await PopulateDropdownsAsync(model);
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(SubscriptionCreateViewModel model)
        {
            if (ModelState.IsValid)
            {
                var result = await _subscriptionService.CreateAsync(model);
                if (result.Success)
                {
                    TempData["Success"] = result.Message;
                    return RedirectToAction(nameof(Index));
                }
                ModelState.AddModelError(string.Empty, result.Message);
            }

            await PopulateDropdownsAsync(model);
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Cancel(int id)
        {
            await _subscriptionService.CancelAsync(id);
            TempData["Success"] = "Subscription cancelled successfully.";
            return RedirectToAction(nameof(Index));
        }

        private async Task PopulateDropdownsAsync(SubscriptionCreateViewModel model)
        {
            var members = await _memberService.GetAllAsync();
            model.Members = new SelectList(
                members.Select(m => new { m.Id, m.FullName }),
                "Id", "FullName"
            );

            var plans = await _membershipPlanService.GetActivePlansAsync();
            model.MembershipPlans = new SelectList(
                plans.Select(p => new { p.Id, Display = $"{p.Name} - ${p.Price}" }),
                "Id", "Display"
            );

            var trainers = await _trainerService.GetAllAsync();
            model.Trainers = new SelectList(
                trainers.Select(t => new { t.Id, t.FullName }),
                "Id", "FullName"
            );
        }
    }
}
