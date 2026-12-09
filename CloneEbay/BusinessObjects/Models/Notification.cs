namespace BusinessObjects.Models;

/// <summary>Table [Notification]. Owner: Member 5. Add navigation properties here when you need them
/// (and configure the relationship in CloneEbayContext.OnModelCreating).</summary>
public class Notification
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public string Type { get; set; } = "";
    public string Title { get; set; } = "";
    public string? Content { get; set; }
    public bool IsRead { get; set; }
    public DateTime CreatedAt { get; set; }
}
