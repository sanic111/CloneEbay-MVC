namespace BusinessObjects.DTOs;

// These are buyer-scoped read models, not database entities or checkout requests.
public sealed record MyBidRow(int ProductId, string Title, string Image, decimal CurrentPrice,
    decimal MyMaximum, int BidCount, DateTime? EndUtc, DateTime LastBidUtc, string Status,
    bool ListingVisible, bool CanBidAgain, bool CanCheckout, bool OrderCreated);

public sealed record MyOfferRow(int OfferId, int ProductId, string Title, string Image,
    decimal ListedPrice, decimal Amount, decimal? AcceptedPrice, string Status,
    DateTime CreatedUtc, DateTime ExpiresUtc, bool ListingVisible, bool CanWithdraw,
    bool CanCheckout, bool OrderCreated);

public sealed class BuyingActivityPage
{
    public const int PageSize = 12;
    public string Tab { get; init; } = "bids";
    public int Page { get; init; } = 1;
    public int Total { get; init; }
    public int BidTotal { get; init; }
    public int OfferTotal { get; init; }
    public int TotalPages => Math.Max(1, (int)Math.Ceiling(Total / (double)PageSize));
    public DateTime ServerUtc { get; init; }
    public IReadOnlyList<MyBidRow> Bids { get; init; } = Array.Empty<MyBidRow>();
    public IReadOnlyList<MyOfferRow> Offers { get; init; } = Array.Empty<MyOfferRow>();
}
