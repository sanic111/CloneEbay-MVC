namespace BusinessObjects.Models;

public class User
{
    public int Id { get; set; }
    public string? Username { get; set; }
    public string? Email { get; set; }
    /// <summary>BCrypt hash - never the plain password.</summary>
    public string? Password { get; set; }
    public string? Role { get; set; }
    public string? AvatarURL { get; set; }

    // ---- columns added by database/02_buyer_extensions.sql ----
    public bool EmailConfirmed { get; set; }
    public string? EmailConfirmToken { get; set; }
    public DateTime? EmailTokenExpiry { get; set; }
    public bool IsLocked { get; set; }
    public DateTime? CreatedAt { get; set; }

    public virtual ICollection<Product> Products { get; set; } = new List<Product>();
}
