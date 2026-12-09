namespace BusinessObjects.Models;

/// <summary>Table [Payment]. Owner: Member 4. Add navigation properties here when you need them
/// (and configure the relationship in CloneEbayContext.OnModelCreating).</summary>
public class Payment
{
    public int Id { get; set; }
    public int? OrderId { get; set; }
    public int? UserId { get; set; }
    public decimal? Amount { get; set; }
    public string? Method { get; set; }
    public string? Status { get; set; }
    public DateTime? PaidAt { get; set; }
    public string? TransactionId { get; set; }
}
