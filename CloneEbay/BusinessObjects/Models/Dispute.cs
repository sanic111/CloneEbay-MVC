namespace BusinessObjects.Models;

/// <summary>Table [Dispute]. Owner: Group 5. Add navigation properties here when you need them
/// (and configure the relationship in CloneEbayContext.OnModelCreating).</summary>
public class Dispute
{
    public int Id { get; set; }
    public int? OrderId { get; set; }
    public int? RaisedBy { get; set; }
    public string? Description { get; set; }
    public string? Status { get; set; }
    public string? Resolution { get; set; }
    public DateTime? CreatedAt { get; set; }
}
