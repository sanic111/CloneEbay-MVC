using System.Net;
using System.Net.Mail;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace Services.Email;

public class SmtpEmailService : IEmailService
{
    private readonly EmailSettings _settings;
    private readonly ILogger<SmtpEmailService> _logger;

    public SmtpEmailService(IOptions<EmailSettings> settings, ILogger<SmtpEmailService> logger)
    {
        _settings = settings.Value;
        _logger = logger;
    }

    public bool Send(string to, string subject, string htmlBody)
    {
        if (!_settings.Enabled)
        {
            _logger.LogWarning("E-mail is disabled (Email:Enabled=false). Mail NOT sent to {To}: {Subject}", to, subject);
            return false;
        }

        try
        {
            using var message = new MailMessage
            {
                From = new MailAddress(_settings.FromAddress, _settings.FromName),
                Subject = subject,
                Body = htmlBody,
                IsBodyHtml = true
            };
            message.To.Add(to);

            using var client = new SmtpClient(_settings.Host, _settings.Port) { EnableSsl = _settings.UseSsl };
            if (!string.IsNullOrEmpty(_settings.User))
                client.Credentials = new NetworkCredential(_settings.User, _settings.Password);

            client.Send(message);
            _logger.LogInformation("E-mail sent to {To}: {Subject}", to, subject);
            return true;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Cannot send e-mail to {To}: {Subject}", to, subject);
            return false;
        }
    }
}
