using Microsoft.AspNetCore.Identity.UI.Services;

namespace NileWings.Web.Services;

/// <summary>
/// A stand-in for a real email service: it writes the message to the log instead of sending it.
/// Part 1 only needs the Identity pages to work, so no SMTP is configured yet.
/// </summary>
public class ConsoleEmailSender : IEmailSender
{
    private readonly ILogger<ConsoleEmailSender> _logger;

    public ConsoleEmailSender(ILogger<ConsoleEmailSender> logger)
    {
        _logger = logger;
    }

    public Task SendEmailAsync(string email, string subject, string htmlMessage)
    {
        _logger.LogInformation("Email to {Email} | {Subject} | {Body}", email, subject, htmlMessage);
        return Task.CompletedTask;
    }
}
