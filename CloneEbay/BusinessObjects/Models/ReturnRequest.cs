namespace BusinessObjects.Models;

/// <summary>Table [ReturnRequest]. Owner: Member 4. Add navigation properties here when you need them
/// (and configure the relationship in CloneEbayContext.OnModelCreating).</summary>
public class ReturnRequest
{
    public int Id { get; set; }
    public int? OrderId { get; set; }
    public int? UserId { get; set; }
    public string? Reason { get; set; }
    public string? Status { get; set; }
    public DateTime? CreatedAt { get; set; }
}
