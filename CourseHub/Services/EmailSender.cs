using Microsoft.AspNetCore.Identity.UI.Services;

namespace CourseHub.Services;

public class EmailSender : IEmailSender
{
    public Task SendEmailAsync(string email, string subject, string htmlMessage)
    {
        // For development, just log to console
        Console.WriteLine($"Sending email to {email} - {subject}: {htmlMessage}");
        return Task.CompletedTask;
    }
}
