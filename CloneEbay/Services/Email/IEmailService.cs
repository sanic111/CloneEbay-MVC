namespace Services.Email;

public interface IEmailService
{
    /// <summary>Returns true when the message was handed to the SMTP server.</summary>
    bool Send(string to, string subject, string htmlBody);
}
