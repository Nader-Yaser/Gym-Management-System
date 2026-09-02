using System.Net;
using System.Net.Mail;
using GymManagement.Services.Interfaces;

namespace GymManagement.Services.Implementations;

public class SmtpSettings
{
    public string Host { get; set; } = string.Empty;
    public int Port { get; set; } = 587;
    public string Username { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
    public string FromEmail { get; set; } = string.Empty;
    public string FromName { get; set; } = "GYM Pro";
    public bool EnableSsl { get; set; } = true;
}

public class EmailService : IEmailService
{
    private readonly SmtpSettings _settings;
    private readonly ILogger<EmailService> _logger;

    public EmailService(IConfiguration configuration, ILogger<EmailService> logger)
    {
        _settings = new SmtpSettings();
        configuration.GetSection("SmtpSettings").Bind(_settings);
        _logger = logger;
    }

    public async Task SendWelcomeEmailAsync(string toEmail, string fullName, string defaultPassword)
    {
        try
        {
            var subject = "Welcome to GYM Pro — Your Account Details";
            var body = $@"
                <html>
                <body style='font-family: Arial, sans-serif; background-color: #1a1d23; color: #e2e8f0; padding: 30px;'>
                    <div style='max-width: 600px; margin: 0 auto; background-color: #212529; border-radius: 12px; padding: 40px; border: 1px solid #495057;'>
                        <div style='text-align: center; margin-bottom: 30px;'>
                            <h1 style='color: #0d6efd;'>🏋️ GYM Pro</h1>
                        </div>
                        <h2 style='color: #f8f9fa;'>Welcome, {fullName}!</h2>
                        <p>Your account has been created by an administrator. Here are your login credentials:</p>
                        <div style='background-color: #2d3238; padding: 20px; border-radius: 8px; margin: 20px 0;'>
                            <p><strong>Email:</strong> {toEmail}</p>
                            <p><strong>Password:</strong> {defaultPassword}</p>
                        </div>
                        <p style='color: #ffc107;'>⚠️ <strong>Important:</strong> Please change your password after your first login for security purposes.</p>
                        <hr style='border-color: #495057; margin: 30px 0;' />
                        <p style='font-size: 12px; color: #6c757d; text-align: center;'>
                            This email was sent automatically. Please do not reply.
                        </p>
                    </div>
                </body>
                </html>";

            using var message = new MailMessage();
            message.From = new MailAddress(_settings.FromEmail, _settings.FromName);
            message.To.Add(new MailAddress(toEmail, fullName));
            message.Subject = subject;
            message.Body = body;
            message.IsBodyHtml = true;

            using var client = new SmtpClient(_settings.Host, _settings.Port);
            client.Credentials = new NetworkCredential(_settings.Username, _settings.Password);
            client.EnableSsl = _settings.EnableSsl;

            await client.SendMailAsync(message);
            _logger.LogInformation("Welcome email sent successfully to {Email}", toEmail);
        }
        catch (Exception ex)
        {
            // Log but don't throw — email failure should not block user creation
            _logger.LogError(ex, "Failed to send welcome email to {Email}. User was still created.", toEmail);
        }
    }
}
