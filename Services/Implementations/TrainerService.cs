using GymManagement.Data;
using GymManagement.Entities;
using GymManagement.Entities.Enums;
using GymManagement.Services.Interfaces;
using GymManagement.ViewModels.Members;
using GymManagement.ViewModels.Trainers;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace GymManagement.Services.Implementations;

public class TrainerService : ITrainerService
{
    private readonly ApplicationDbContext _context;
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly IEmailService _emailService;
    private readonly ILogger<TrainerService> _logger;

    private const string DefaultPassword = "Welcome@123";

    public TrainerService(
        ApplicationDbContext context,
        UserManager<ApplicationUser> userManager,
        IEmailService emailService,
        ILogger<TrainerService> logger)
    {
        _context = context;
        _userManager = userManager;
        _emailService = emailService;
        _logger = logger;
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

    public async Task<(bool Success, string Message)> CreateAsync(TrainerCreateViewModel model)
    {
        try
        {
            // Check for duplicate email in Trainers table
            if (await EmailExistsAsync(model.Email))
            {
                return (false, "This email address is already registered as a trainer.");
            }

            // Check for duplicate email in Identity table
            var existingUser = await _userManager.FindByEmailAsync(model.Email);
            if (existingUser != null)
            {
                return (false, "This email address is already registered in the system.");
            }

            // Create the Trainer entity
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

            // Create an Identity user with default password
            var user = new ApplicationUser
            {
                UserName = model.Email,
                Email = model.Email,
                FirstName = model.FullName,
                LastName = string.Empty,
                TrainerId = trainer.Id
            };

            var result = await _userManager.CreateAsync(user, DefaultPassword);
            if (result.Succeeded)
            {
                await _userManager.AddToRoleAsync(user, "Trainer");

                // Link the trainer to the identity user
                trainer.ApplicationUserId = user.Id;
                _context.Trainers.Update(trainer);
                await _context.SaveChangesAsync();

                // Send welcome email
                await _emailService.SendWelcomeEmailAsync(model.Email, model.FullName, DefaultPassword);

                return (true, "Trainer created successfully. Login credentials have been sent to their email.");
            }
            else
            {
                var errors = string.Join(", ", result.Errors.Select(e => e.Description));
                _logger.LogWarning("Failed to create Identity user for trainer {Email}: {Errors}", model.Email, errors);
                return (true, $"Trainer created but Identity account could not be set up: {errors}");
            }
        }
        catch (DbUpdateException ex)
        {
            _logger.LogError(ex, "Database error creating trainer with email {Email}", model.Email);
            return (false, "A database error occurred. The email may already be in use.");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Unexpected error creating trainer with email {Email}", model.Email);
            return (false, "An unexpected error occurred while creating the trainer. Please try again.");
        }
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

    public async Task<bool> EmailExistsAsync(string email, int? excludeId = null)
    {
        var query = _context.Trainers.AsQueryable();
        if (excludeId.HasValue)
        {
            query = query.Where(t => t.Id != excludeId.Value);
        }
        return await query.AnyAsync(t => t.Email.ToLower() == email.ToLower());
    }
}
