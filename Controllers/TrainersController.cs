using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using GymManagement.Services.Interfaces;
using GymManagement.ViewModels.Trainers;
using System.Threading.Tasks;

namespace GymManagement.Controllers
{
    [Authorize(Roles = "Admin")]
    public class TrainersController : Controller
    {
        private readonly ITrainerService _trainerService;

        public TrainersController(ITrainerService trainerService)
        {
            _trainerService = trainerService;
        }

        public async Task<IActionResult> Index(string? searchTerm = null)
        {
            ViewData["SearchTerm"] = searchTerm;
            var trainers = await _trainerService.GetAllAsync(searchTerm);
            return View(trainers);
        }

        public async Task<IActionResult> Details(int id)
        {
            var trainer = await _trainerService.GetByIdAsync(id);
            if (trainer == null) return NotFound();
            return View(trainer);
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View(new TrainerCreateViewModel { HireDate = DateTime.Today });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(TrainerCreateViewModel model)
        {
            if (!ModelState.IsValid) return View(model);

            var (success, message) = await _trainerService.CreateAsync(model);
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
            var trainer = await _trainerService.GetForEditAsync(id);
            if (trainer == null) return NotFound();
            return View(trainer);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, TrainerEditViewModel model)
        {
            if (id != model.Id) return NotFound();
            if (!ModelState.IsValid) return View(model);

            await _trainerService.UpdateAsync(model);
            TempData["Success"] = "Trainer updated successfully.";
            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> Delete(int id)
        {
            var trainer = await _trainerService.GetByIdAsync(id);
            if (trainer == null) return NotFound();
            return View(trainer);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            await _trainerService.DeleteAsync(id);
            TempData["Success"] = "Trainer removed successfully.";
            return RedirectToAction(nameof(Index));
        }

        // Remote validation endpoint for duplicate email check
        [HttpGet]
        [AllowAnonymous]
        public async Task<IActionResult> CheckEmail(string email, int? id = null)
        {
            var exists = await _trainerService.EmailExistsAsync(email, id);
            if (exists)
                return Json("This email address is already registered.");

            return Json(true);
        }
    }
}
