namespace BusinessObjects.Models;

/// <summary>Private maximum bid. Never serialize this entity to another buyer.</summary>
public class Bid
{
    public int Id { get; set; }
    public int? ProductId { get; set; }
    public int? BidderId { get; set; }
    public decimal? Amount { get; set; }
    public DateTime? BidTime { get; set; }
    public Guid? RequestId { get; set; }
}
