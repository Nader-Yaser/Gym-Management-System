using GymManagement.Data;
using GymManagement.Entities;
using GymManagement.Services.Interfaces;
using GymManagement.ViewModels.MembershipPlans;
using Microsoft.EntityFrameworkCore;

namespace GymManagement.Services.Implementations;

public class MembershipPlanService : IMembershipPlanService
{
    private readonly ApplicationDbContext _context;

    public MembershipPlanService(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<MembershipPlanViewModel>> GetAllAsync()
    {
        return await _context.MembershipPlans.Select(p => new MembershipPlanViewModel
        {
            Id = p.Id,
            Name = p.Name,
            Description = p.Description,
            Price = p.Price,
            DurationInDays = p.DurationInDays,
            IsActive = p.IsActive
        }).ToListAsync();
    }

    public async Task<MembershipPlanViewModel?> GetByIdAsync(int id)
    {
        var plan = await _context.MembershipPlans.FindAsync(id);
        if (plan == null) return null;

        return new MembershipPlanViewModel
        {
            Id = plan.Id,
            Name = plan.Name,
            Description = plan.Description,
            Price = plan.Price,
            DurationInDays = plan.DurationInDays,
            IsActive = plan.IsActive
        };
    }

    public async Task CreateAsync(MembershipPlanViewModel model)
    {
        var plan = new MembershipPlan
        {
            Name = model.Name,
            Description = model.Description,
            Price = model.Price,
            DurationInDays = model.DurationInDays,
            IsActive = model.IsActive
        };

        _context.MembershipPlans.Add(plan);
        await _context.SaveChangesAsync();
    }

    public async Task UpdateAsync(MembershipPlanViewModel model)
    {
        var plan = await _context.MembershipPlans.FindAsync(model.Id);
        if (plan != null)
        {
            plan.Name = model.Name;
            plan.Description = model.Description;
            plan.Price = model.Price;
            plan.DurationInDays = model.DurationInDays;
            plan.IsActive = model.IsActive;

            _context.MembershipPlans.Update(plan);
            await _context.SaveChangesAsync();
        }
    }

    public async Task DeleteAsync(int id)
    {
        var plan = await _context.MembershipPlans.FindAsync(id);
        if (plan != null)
        {
            _context.MembershipPlans.Remove(plan);
            await _context.SaveChangesAsync();
        }
    }

    public async Task<IEnumerable<MembershipPlanViewModel>> GetActivePlansAsync()
    {
        return await _context.MembershipPlans
            .Where(p => p.IsActive)
            .Select(p => new MembershipPlanViewModel
            {
                Id = p.Id,
                Name = p.Name,
                Description = p.Description,
                Price = p.Price,
                DurationInDays = p.DurationInDays,
                IsActive = p.IsActive
            }).ToListAsync();
    }
}
