using GymManagement.ViewModels.Members;

namespace GymManagement.Services.Interfaces;

public interface IMemberService
{
    Task<IEnumerable<MemberListViewModel>> GetAllAsync(string? searchTerm = null);
    Task<MemberDetailsViewModel?> GetByIdAsync(int id);
    Task CreateAsync(MemberCreateViewModel model);
    Task<MemberEditViewModel?> GetForEditAsync(int id);
    Task UpdateAsync(MemberEditViewModel model);
    Task DeleteAsync(int id);
    Task<bool> ExistsAsync(int id);
}
