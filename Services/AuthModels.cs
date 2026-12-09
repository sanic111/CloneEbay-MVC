using BusinessObjects.Models;

namespace Services;

public class RegisterRequest
{
    public string? Username { get; set; }
    public string? Email { get; set; }
    public string? Password { get; set; }
    public string? ConfirmPassword { get; set; }
}

public class RegisterResult
{
    public string Email { get; set; } = "";
    /// <summary>The confirmation link that was e-mailed (shown on screen in Development when no SMTP is configured).</summary>
    public string ConfirmLink { get; set; } = "";
    public bool EmailSent { get; set; }
}
