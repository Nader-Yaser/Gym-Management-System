using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using GymManagement.Services.Interfaces;
using GymManagement.ViewModels.Members;
using System.Threading.Tasks;

namespace GymManagement.Controllers
{
    [Authorize(Roles = "Admin")]
    public class MembersController : Controller
    {
        private readonly IMemberService _memberService;

        public MembersController(IMemberService memberService)
        {
            _memberService = memberService;
        }

        public async Task<IActionResult> Index(string? searchTerm = null)
        {
            ViewData["SearchTerm"] = searchTerm;
            var members = await _memberService.GetAllAsync(searchTerm);
            return View(members);
        }

        public async Task<IActionResult> Details(int id)
        {
            var member = await _memberService.GetByIdAsync(id);
            if (member == null) return NotFound();
            return View(member);
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(MemberCreateViewModel model)
        {
            if (!ModelState.IsValid) return View(model);

            var (success, message) = await _memberService.CreateAsync(model);
            if (!success)
            {
                TempData["Error"] = message;
                return View(model);
            }

            TempData["Success"] = message;
            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var member = await _memberService.GetForEditAsync(id);
            if (member == null) return NotFound();
            return View(member);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, MemberEditViewModel model)
        {
            if (id != model.Id) return NotFound();
            if (!ModelState.IsValid) return View(model);

            await _memberService.UpdateAsync(model);
            TempData["Success"] = "Member updated successfully.";
            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> Delete(int id)
        {
            var member = await _memberService.GetByIdAsync(id);
            if (member == null) return NotFound();
            return View(member);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            await _memberService.DeleteAsync(id);
            TempData["Success"] = "Member deleted successfully.";
            return RedirectToAction(nameof(Index));
        }

        // Remote validation endpoint for duplicate email check
        [HttpGet]
        [AllowAnonymous]
        public async Task<IActionResult> CheckEmail(string email, int? id = null)
        {
            var exists = await _memberService.EmailExistsAsync(email, id);
            if (exists)
                return Json("This email address is already registered.");

            return Json(true);
        }
    }
}
