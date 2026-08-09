using GymManagement.ViewModels.MembershipPlans;

namespace GymManagement.Services.Interfaces;

public interface IMembershipPlanService
{
    Task<IEnumerable<MembershipPlanViewModel>> GetAllAsync();
    Task<MembershipPlanViewModel?> GetByIdAsync(int id);
    Task CreateAsync(MembershipPlanViewModel model);
    Task UpdateAsync(MembershipPlanViewModel model);
    Task DeleteAsync(int id);
    Task<IEnumerable<MembershipPlanViewModel>> GetActivePlansAsync();
}
