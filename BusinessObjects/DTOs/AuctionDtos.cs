namespace BusinessObjects.DTOs;

public sealed class AuctionSnapshot
{
    public int ProductId { get; set; }
    public decimal CurrentPrice { get; set; }
    public int BidCount { get; set; }
    public decimal? MinimumBid { get; set; }
    public decimal? MyMaximumBid { get; set; }
    public bool ReserveNotMet { get; set; }
    public bool CanBid { get; set; }
    public bool CanBuyNow { get; set; }
    public string Status { get; set; } = "Unavailable";
    public string MyStatus { get; set; } = "NotParticipating";
    public DateTime? EndUtc { get; set; }
    public DateTime ServerUtc { get; set; }
    public List<PublicBidEvent> History { get; set; } = new();
}

// Deliberately excludes private maximum bids and account IDs.
public sealed record PublicBidEvent(string Bidder, decimal CurrentPrice, DateTime? TimeUtc);
public sealed record BidSubmission(bool Success, string Message);
