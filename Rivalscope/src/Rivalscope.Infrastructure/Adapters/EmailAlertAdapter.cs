using System.Net.Mail;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;

namespace Rivalscope.Infrastructure.Adapters;

public class EmailAlertAdapter
{
    private readonly string? _smtpHost;
    private readonly int _smtpPort;
    private readonly string? _smtpUser;
    private readonly string? _smtpPass;
    private readonly string? _fromAddress;
    private readonly ILogger<EmailAlertAdapter> _logger;

    public EmailAlertAdapter(IConfiguration config, ILogger<EmailAlertAdapter> logger)
    {
        _smtpHost = config["Email:SmtpHost"];
        _smtpPort = int.TryParse(config["Email:SmtpPort"], out var port) ? port : 587;
        _smtpUser = config["Email:SmtpUser"];
        _smtpPass = config["Email:SmtpPassword"];
        _fromAddress = config["Email:FromAddress"];
        _logger = logger;
    }

    public async Task<bool> SendAlertAsync(string email, string subject, string body)
    {
        _logger.LogInformation("Sending email alert to {Recipient}, subject: {Subject}", email, subject);

        if (string.IsNullOrWhiteSpace(_smtpHost) || string.IsNullOrWhiteSpace(_fromAddress))
        {
            _logger.LogWarning("SMTP not configured, cannot send email to {Recipient}", email);
            return false;
        }

        try
        {
            using var client = new SmtpClient(_smtpHost, _smtpPort)
            {
                EnableSsl = true,
            };

            if (!string.IsNullOrWhiteSpace(_smtpUser) && !string.IsNullOrWhiteSpace(_smtpPass))
            {
                client.Credentials = new System.Net.NetworkCredential(_smtpUser, _smtpPass);
            }

            using var mail = new MailMessage(_fromAddress, email, subject, body);
            await client.SendMailAsync(mail);
            _logger.LogInformation("Email alert delivered to {Recipient}", email);
            return true;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to send email alert to {Recipient}, subject: {Subject}", email, subject);
            return false;
        }
    }
}
