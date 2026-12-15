namespace BusinessObjects.Models;

/// <summary>Table [Bid]. Owner: Later. Add navigation properties here when you need them
/// (and configure the relationship in CloneEbayContext.OnModelCreating).</summary>
public class Bid
{
    public int Id { get; set; }
    public int? ProductId { get; set; }
    public int? BidderId { get; set; }
    public decimal? Amount { get; set; }
    public DateTime? BidTime { get; set; }
}
