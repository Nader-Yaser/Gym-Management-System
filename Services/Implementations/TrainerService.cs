using GymManagement.Data;
using GymManagement.Entities;
using GymManagement.Entities.Enums;
using GymManagement.Services.Interfaces;
using GymManagement.ViewModels.Members;
using GymManagement.ViewModels.Trainers;
using Microsoft.EntityFrameworkCore;

namespace GymManagement.Services.Implementations;

public class TrainerService : ITrainerService
{
    private readonly ApplicationDbContext _context;

    public TrainerService(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<TrainerListViewModel>> GetAllAsync(string? searchTerm = null)
    {
        var query = _context.Trainers.Include(t => t.Subscriptions).AsQueryable();

        if (!string.IsNullOrWhiteSpace(searchTerm))
        {
            var term = searchTerm.ToLower();
            query = query.Where(t => t.FullName.ToLower().Contains(term) ||
                                    t.Specialization!.ToLower().Contains(term) ||
                                    t.Email.ToLower().Contains(term));
        }

        var trainers = await query.ToListAsync();

        return trainers.Select(t => new TrainerListViewModel
        {
            Id = t.Id,
            FullName = t.FullName,
            Specialization = t.Specialization,
            Phone = t.Phone,
            Email = t.Email,
            Salary = t.Salary,
            IsAvailable = t.IsAvailable,
            ActiveMemberCount = t.Subscriptions.Count(s => s.Status == SubscriptionStatus.Active)
        });
    }

    public async Task<TrainerDetailsViewModel?> GetByIdAsync(int id)
    {
        var trainer = await _context.Trainers
            .Include(t => t.Subscriptions.Where(s => s.Status == SubscriptionStatus.Active))
                .ThenInclude(s => s.Member)
            .FirstOrDefaultAsync(t => t.Id == id);

        if (trainer == null) return null;

        return new TrainerDetailsViewModel
        {
            Id = trainer.Id,
            FullName = trainer.FullName,
            Specialization = trainer.Specialization,
            Phone = trainer.Phone,
            Email = trainer.Email,
            Salary = trainer.Salary,
            HireDate = trainer.HireDate,
            IsAvailable = trainer.IsAvailable,
            AssignedMembers = trainer.Subscriptions
                .Where(s => s.Member != null)
                .Select(s => new MemberListViewModel
                {
                    Id = s.Member!.Id,
                    FullName = $"{s.Member.FirstName} {s.Member.LastName}",
                    Email = s.Member.Email,
                    PhoneNumber = s.Member.PhoneNumber,
                    JoinDate = s.Member.JoinDate,
                    IsActive = s.Member.IsActive
                }).DistinctBy(m => m.Id).ToList()
        };
    }

    public async Task CreateAsync(TrainerCreateViewModel model)
    {
        var trainer = new Trainer
        {
            FullName = model.FullName,
            Specialization = model.Specialization,
            Phone = model.Phone,
            Email = model.Email,
            Salary = model.Salary,
            HireDate = model.HireDate,
            IsAvailable = true
        };

        _context.Trainers.Add(trainer);
        await _context.SaveChangesAsync();
    }

    public async Task<TrainerEditViewModel?> GetForEditAsync(int id)
    {
        var trainer = await _context.Trainers.FindAsync(id);
        if (trainer == null) return null;

        return new TrainerEditViewModel
        {
            Id = trainer.Id,
            FullName = trainer.FullName,
            Specialization = trainer.Specialization,
            Phone = trainer.Phone,
            Email = trainer.Email,
            Salary = trainer.Salary,
            HireDate = trainer.HireDate,
            IsAvailable = trainer.IsAvailable
        };
    }

    public async Task UpdateAsync(TrainerEditViewModel model)
    {
        var trainer = await _context.Trainers.FindAsync(model.Id);
        if (trainer != null)
        {
            trainer.FullName = model.FullName;
            trainer.Specialization = model.Specialization;
            trainer.Phone = model.Phone;
            trainer.Email = model.Email;
            trainer.Salary = model.Salary;
            trainer.HireDate = model.HireDate;
            trainer.IsAvailable = model.IsAvailable;

            _context.Trainers.Update(trainer);
            await _context.SaveChangesAsync();
        }
    }

    public async Task DeleteAsync(int id)
    {
        var trainer = await _context.Trainers.FindAsync(id);
        if (trainer != null)
        {
            _context.Trainers.Remove(trainer);
            await _context.SaveChangesAsync();
        }
    }
}
