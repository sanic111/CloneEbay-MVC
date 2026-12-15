namespace BusinessObjects.DTOs;

// Only the authenticated owner's offers are projected. No seller thresholds or other buyers' data.
public sealed record OfferEntry(int Id, decimal Amount, string Status, decimal? AcceptedPrice,
    DateTime CreatedUtc, DateTime ExpiresUtc, bool Purchased, bool CanWithdraw, bool CanCheckout);
public sealed class OfferSnapshot
{
    public int ProductId { get; set; }
    public decimal ListedPrice { get; set; }
    public bool Available { get; set; }
    public int AttemptsRemaining { get; set; }
    public bool CanSubmit { get; set; }
    public DateTime ServerUtc { get; set; }
    public List<OfferEntry> Offers { get; set; } = new();
}
public sealed record OfferSubmission(bool Success, string Message, string? Status = null);
