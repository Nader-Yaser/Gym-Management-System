using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using GymManagement.Data;
using GymManagement.Entities;
using GymManagement.ViewModels.Auth;
using GymManagement.Services.Interfaces;

namespace GymManagement.Controllers;

public class AuthController : Controller
{
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly SignInManager<ApplicationUser> _signInManager;
    private readonly IJwtTokenService _jwtTokenService;
    private readonly ApplicationDbContext _context;

    public AuthController(
        UserManager<ApplicationUser> userManager,
        SignInManager<ApplicationUser> signInManager,
        IJwtTokenService jwtTokenService,
        ApplicationDbContext context)
    {
        _userManager = userManager;
        _signInManager = signInManager;
        _jwtTokenService = jwtTokenService;
        _context = context;
    }

    [HttpGet]
    public IActionResult Login(string? returnUrl = null)
    {
        if (User.Identity?.IsAuthenticated == true)
        {
            return RedirectToRoleHome();
        }
        ViewData["ReturnUrl"] = returnUrl;
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Login(LoginViewModel model, string? returnUrl = null)
    {
        ViewData["ReturnUrl"] = returnUrl;
        if (!ModelState.IsValid) return View(model);

        var result = await _signInManager.PasswordSignInAsync(model.Email, model.Password, model.RememberMe, lockoutOnFailure: false);
        if (result.Succeeded)
        {
            if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl))
            {
                return LocalRedirect(returnUrl);
            }

            // Role-based redirect
            var user = await _userManager.FindByEmailAsync(model.Email);
            if (user != null)
            {
                var roles = await _userManager.GetRolesAsync(user);
                if (roles.Contains("Admin"))
                    return RedirectToAction("Index", "Dashboard");
                if (roles.Contains("Trainer"))
                    return RedirectToAction("Index", "TrainerPortal");
                if (roles.Contains("Member"))
                    return RedirectToAction("Index", "MemberPortal");
            }

            return RedirectToAction("Index", "Dashboard");
        }

        ModelState.AddModelError(string.Empty, "Invalid email or password.");
        return View(model);
    }

    [HttpGet]
    public IActionResult Register()
    {
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Register(RegisterViewModel model)
    {
        if (!ModelState.IsValid) return View(model);

        var user = new ApplicationUser
        {
            UserName = model.Email,
            Email = model.Email,
            FirstName = model.FirstName,
            LastName = model.LastName
        };

        var result = await _userManager.CreateAsync(user, model.Password);
        if (result.Succeeded)
        {
            // Assign role (default to Member if not specified)
            var role = model.Role ?? "Member";
            if (role != "Admin" && role != "Trainer" && role != "Member")
                role = "Member";

            await _userManager.AddToRoleAsync(user, role);

            // Auto-create business entity and link via FK
            if (role == "Member")
            {
                var memberEntity = new Member
                {
                    FirstName = model.FirstName,
                    LastName = model.LastName,
                    Email = model.Email,
                    JoinDate = DateTime.UtcNow,
                    IsActive = true,
                    ApplicationUserId = user.Id
                };
                _context.Members.Add(memberEntity);
                await _context.SaveChangesAsync();

                // Link back on the user side
                user.MemberId = memberEntity.Id;
                await _userManager.UpdateAsync(user);
            }
            else if (role == "Trainer")
            {
                var trainerEntity = new Trainer
                {
                    FullName = $"{model.FirstName} {model.LastName}",
                    Email = model.Email,
                    HireDate = DateTime.UtcNow,
                    IsAvailable = true,
                    ApplicationUserId = user.Id
                };
                _context.Trainers.Add(trainerEntity);
                await _context.SaveChangesAsync();

                // Link back on the user side
                user.TrainerId = trainerEntity.Id;
                await _userManager.UpdateAsync(user);
            }

            await _signInManager.SignInAsync(user, isPersistent: false);

            // Redirect to appropriate portal
            if (role == "Trainer")
                return RedirectToAction("Index", "TrainerPortal");

            return RedirectToAction("Index", "MemberPortal");
        }

        foreach (var error in result.Errors)
            ModelState.AddModelError(string.Empty, error.Description);

        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Logout()
    {
        await _signInManager.SignOutAsync();
        return RedirectToAction("Login");
    }

    [HttpGet]
    public IActionResult AccessDenied()
    {
        return View();
    }

    private IActionResult RedirectToRoleHome()
    {
        if (User.IsInRole("Admin"))
            return RedirectToAction("Index", "Dashboard");
        if (User.IsInRole("Trainer"))
            return RedirectToAction("Index", "TrainerPortal");
        if (User.IsInRole("Member"))
            return RedirectToAction("Index", "MemberPortal");

        return RedirectToAction("Index", "Dashboard");
    }
}
