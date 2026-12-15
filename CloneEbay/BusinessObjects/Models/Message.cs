namespace BusinessObjects.Models;

/// <summary>Table [Message]. Owner: Group 5. Add navigation properties here when you need them
/// (and configure the relationship in CloneEbayContext.OnModelCreating).</summary>
public class Message
{
    public int Id { get; set; }
    public int? SenderId { get; set; }
    public int? ReceiverId { get; set; }
    public string? Content { get; set; }
    public DateTime? Timestamp { get; set; }
}
