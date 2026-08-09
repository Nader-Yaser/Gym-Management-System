using GymManagement.ViewModels.Trainers;

namespace GymManagement.Services.Interfaces;

public interface ITrainerService
{
    Task<IEnumerable<TrainerListViewModel>> GetAllAsync(string? searchTerm = null);
    Task<TrainerDetailsViewModel?> GetByIdAsync(int id);
    Task CreateAsync(TrainerCreateViewModel model);
    Task<TrainerEditViewModel?> GetForEditAsync(int id);
    Task UpdateAsync(TrainerEditViewModel model);
    Task DeleteAsync(int id);
}
