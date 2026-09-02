using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using GymManagement.Services.Interfaces;

namespace GymManagement.Controllers;

[AllowAnonymous]
public class HomeController : Controller
{
    private readonly IMembershipPlanService _planService;

    public HomeController(IMembershipPlanService planService)
    {
        _planService = planService;
    }

    public async Task<IActionResult> Index()
    {
        // If already logged in, redirect to their portal
        if (User.Identity?.IsAuthenticated == true)
        {
            if (User.IsInRole("Admin")) return RedirectToAction("Index", "Dashboard");
            if (User.IsInRole("Trainer")) return RedirectToAction("Index", "TrainerPortal");
            if (User.IsInRole("Member")) return RedirectToAction("Index", "MemberPortal");
        }

        var plans = await _planService.GetActivePlansAsync();
        return View(plans);
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View("~/Views/Shared/Error.cshtml");
    }
}
