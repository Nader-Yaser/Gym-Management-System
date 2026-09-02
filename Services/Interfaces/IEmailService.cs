namespace GymManagement.Services.Interfaces;

public interface IEmailService
{
    Task SendWelcomeEmailAsync(string toEmail, string fullName, string defaultPassword);
}
