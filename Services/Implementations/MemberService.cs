using GymManagement.Data;
using GymManagement.Entities;
using GymManagement.Entities.Enums;
using GymManagement.Services.Interfaces;
using GymManagement.ViewModels.Members;
using GymManagement.ViewModels.Subscriptions;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace GymManagement.Services.Implementations;

public class MemberService : IMemberService
{
    private readonly ApplicationDbContext _context;
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly IEmailService _emailService;
    private readonly ILogger<MemberService> _logger;

    private const string DefaultPassword = "Welcome@123";

    public MemberService(
        ApplicationDbContext context,
        UserManager<ApplicationUser> userManager,
        IEmailService emailService,
        ILogger<MemberService> logger)
    {
        _context = context;
        _userManager = userManager;
        _emailService = emailService;
        _logger = logger;
    }

    public async Task<IEnumerable<MemberListViewModel>> GetAllAsync(string? searchTerm = null)
    {
        var query = _context.Members.Include(m => m.Subscriptions).AsQueryable();

        if (!string.IsNullOrWhiteSpace(searchTerm))
        {
            var term = searchTerm.ToLower();
            query = query.Where(m => m.FirstName.ToLower().Contains(term) ||
                                     m.LastName.ToLower().Contains(term) ||
                                     m.Email.ToLower().Contains(term));
        }

        var members = await query.ToListAsync();

        return members.Select(m => new MemberListViewModel
        {
            Id = m.Id,
            FullName = $"{m.FirstName} {m.LastName}",
            Email = m.Email,
            PhoneNumber = m.PhoneNumber,
            JoinDate = m.JoinDate,
            IsActive = m.IsActive,
            ActiveSubscriptionCount = m.Subscriptions.Count(s => s.Status == SubscriptionStatus.Active)
        });
    }

    public async Task<MemberDetailsViewModel?> GetByIdAsync(int id)
    {
        var member = await _context.Members
            .Include(m => m.Subscriptions)
                .ThenInclude(s => s.MembershipPlan)
            .Include(m => m.Subscriptions)
                .ThenInclude(s => s.Trainer)
            .FirstOrDefaultAsync(m => m.Id == id);

        if (member == null) return null;

        return new MemberDetailsViewModel
        {
            Id = member.Id,
            FirstName = member.FirstName,
            LastName = member.LastName,
            Email = member.Email,
            PhoneNumber = member.PhoneNumber,
            DateOfBirth = member.DateOfBirth,
            Gender = member.Gender,
            EmergencyContact = member.EmergencyContact,
            JoinDate = member.JoinDate,
            IsActive = member.IsActive,
            Subscriptions = member.Subscriptions.Select(s => new SubscriptionListViewModel
            {
                Id = s.Id,
                MemberName = $"{member.FirstName} {member.LastName}",
                PlanName = s.MembershipPlan?.Name ?? "N/A",
                TrainerName = s.Trainer?.FullName,
                StartDate = s.StartDate,
                EndDate = s.EndDate,
                PricePaid = s.PricePaid,
                Status = s.Status.ToString(),
                PaymentMethod = s.PaymentMethod
            }).ToList()
        };
    }

    public async Task<(bool Success, string Message)> CreateAsync(MemberCreateViewModel model)
    {
        try
        {
            // Check for duplicate email in Members table
            if (await EmailExistsAsync(model.Email))
            {
                return (false, "This email address is already registered as a member.");
            }

            // Check for duplicate email in Identity table
            var existingUser = await _userManager.FindByEmailAsync(model.Email);
            if (existingUser != null)
            {
                return (false, "This email address is already registered in the system.");
            }

            // Create the Member entity
            var member = new Member
            {
                FirstName = model.FirstName,
                LastName = model.LastName,
                Email = model.Email,
                PhoneNumber = model.PhoneNumber,
                DateOfBirth = model.DateOfBirth ?? DateTime.UtcNow,
                Gender = model.Gender,
                EmergencyContact = model.EmergencyContact,
                JoinDate = DateTime.UtcNow,
                IsActive = true
            };

            _context.Members.Add(member);
            await _context.SaveChangesAsync();

            // Create an Identity user with default password
            var user = new ApplicationUser
            {
                UserName = model.Email,
                Email = model.Email,
                FirstName = model.FirstName,
                LastName = model.LastName,
                MemberId = member.Id
            };

            var result = await _userManager.CreateAsync(user, DefaultPassword);
            if (result.Succeeded)
            {
                await _userManager.AddToRoleAsync(user, "Member");

                // Link the member to the identity user
                member.ApplicationUserId = user.Id;
                _context.Members.Update(member);
                await _context.SaveChangesAsync();

                // Send welcome email
                var fullName = $"{model.FirstName} {model.LastName}";
                await _emailService.SendWelcomeEmailAsync(model.Email, fullName, DefaultPassword);

                return (true, "Member created successfully. Login credentials have been sent to their email.");
            }
            else
            {
                // Identity user creation failed — log but member entity is already created
                var errors = string.Join(", ", result.Errors.Select(e => e.Description));
                _logger.LogWarning("Failed to create Identity user for member {Email}: {Errors}", model.Email, errors);
                return (true, $"Member created but Identity account could not be set up: {errors}");
            }
        }
        catch (DbUpdateException ex)
        {
            _logger.LogError(ex, "Database error creating member with email {Email}", model.Email);
            return (false, "A database error occurred. The email may already be in use.");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Unexpected error creating member with email {Email}", model.Email);
            return (false, "An unexpected error occurred while creating the member. Please try again.");
        }
    }

    public async Task<MemberEditViewModel?> GetForEditAsync(int id)
    {
        var member = await _context.Members.FindAsync(id);
        if (member == null) return null;

        return new MemberEditViewModel
        {
            Id = member.Id,
            FirstName = member.FirstName,
            LastName = member.LastName,
            Email = member.Email,
            PhoneNumber = member.PhoneNumber,
            DateOfBirth = member.DateOfBirth,
            Gender = member.Gender,
            EmergencyContact = member.EmergencyContact,
            IsActive = member.IsActive
        };
    }

    public async Task UpdateAsync(MemberEditViewModel model)
    {
        var member = await _context.Members.FindAsync(model.Id);
        if (member != null)
        {
            member.FirstName = model.FirstName;
            member.LastName = model.LastName;
            member.Email = model.Email;
            member.PhoneNumber = model.PhoneNumber;
            member.DateOfBirth = model.DateOfBirth ?? member.DateOfBirth;
            member.Gender = model.Gender;
            member.EmergencyContact = model.EmergencyContact;
            member.IsActive = model.IsActive;

            _context.Members.Update(member);
            await _context.SaveChangesAsync();
        }
    }

    public async Task DeleteAsync(int id)
    {
        var member = await _context.Members.FindAsync(id);
        if (member != null)
        {
            _context.Members.Remove(member);
            await _context.SaveChangesAsync();
        }
    }

    public async Task<bool> ExistsAsync(int id)
    {
        return await _context.Members.AnyAsync(m => m.Id == id);
    }

    public async Task<bool> EmailExistsAsync(string email, int? excludeId = null)
    {
        var query = _context.Members.AsQueryable();
        if (excludeId.HasValue)
        {
            query = query.Where(m => m.Id != excludeId.Value);
        }
        return await query.AnyAsync(m => m.Email.ToLower() == email.ToLower());
    }
}
