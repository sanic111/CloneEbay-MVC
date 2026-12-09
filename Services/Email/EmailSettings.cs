namespace Services.Email;

/// <summary>Bound from the "Email" section. Enabled=false -> mails are only written to the log (development).</summary>
public class EmailSettings
{
    public bool Enabled { get; set; }
    public string Host { get; set; } = "localhost";
    public int Port { get; set; } = 25;
    public bool UseSsl { get; set; }
    public string User { get; set; } = "";
    public string Password { get; set; } = "";
    public string FromAddress { get; set; } = "no-reply@cloneebay.local";
    public string FromName { get; set; } = "CloneEbay";
}
