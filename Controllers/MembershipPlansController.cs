using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using GymManagement.Services.Interfaces;
using GymManagement.ViewModels.MembershipPlans;
using System.Threading.Tasks;

namespace GymManagement.Controllers
{
    [Authorize(Roles = "Admin")]
    public class MembershipPlansController : Controller
    {
        private readonly IMembershipPlanService _membershipPlanService;

        public MembershipPlansController(IMembershipPlanService membershipPlanService)
        {
            _membershipPlanService = membershipPlanService;
        }

        public async Task<IActionResult> Index()
        {
            var plans = await _membershipPlanService.GetAllAsync();
            return View(plans);
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View(new MembershipPlanViewModel { IsActive = true });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(MembershipPlanViewModel model)
        {
            if (!ModelState.IsValid) return View(model);
            await _membershipPlanService.CreateAsync(model);
            TempData["Success"] = "Membership plan created successfully.";
            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var plan = await _membershipPlanService.GetByIdAsync(id);
            if (plan == null) return NotFound();
            return View(plan);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, MembershipPlanViewModel model)
        {
            if (id != model.Id) return NotFound();
            if (!ModelState.IsValid) return View(model);

            await _membershipPlanService.UpdateAsync(model);
            TempData["Success"] = "Membership plan updated successfully.";
            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> Delete(int id)
        {
            var plan = await _membershipPlanService.GetByIdAsync(id);
            if (plan == null) return NotFound();
            return View(plan);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            await _membershipPlanService.DeleteAsync(id);
            TempData["Success"] = "Membership plan deleted successfully.";
            return RedirectToAction(nameof(Index));
        }
    }
}
