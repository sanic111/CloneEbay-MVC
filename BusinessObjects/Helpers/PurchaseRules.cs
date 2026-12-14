using BusinessObjects.Models;

namespace BusinessObjects.Helpers;

public static class PurchaseRules
{
    public const string FixedPrice = "FixedPrice";
    public const string AuctionBuyItNow = "AuctionBuyItNow";
    public const string AuctionWon = "AuctionWon";
    public const string BestOffer = "BestOffer";
    public static bool IsSpecial(string? type) => type is AuctionBuyItNow or AuctionWon or BestOffer;
    public static bool ValidSource(string? type, int? offerId) => type switch
    {
        FixedPrice or AuctionBuyItNow or AuctionWon => offerId == null,
        BestOffer => offerId is > 0,
        _ => false
    };
    // State comes from the database, not the request. Called again within the order transaction.
    public static decimal? ResolveSpecialPrice(Product p, string type, int buyerId, int stock,
        bool hasValidBids, AuctionResult? result, Offer? offer, DateTime now)
    {
        if (buyerId <= 0 || !p.IsActive || p.SellerId == buyerId || stock < 1) return null;
        decimal? price = type switch
        {
            AuctionBuyItNow when p.IsAuction == true && stock == 1 && p.AuctionEndTime.HasValue && p.AuctionEndTime.Value > now && !hasValidBids && result == null => p.BuyItNowPrice,
            AuctionWon when p.IsAuction == true && stock == 1 && p.AuctionEndTime.HasValue && p.AuctionEndTime.Value <= now && result != null && result.ProductId == p.Id && BuyingActivityRules.CanCheckoutAuction(result, buyerId, true) => result.FinalPrice,
            BestOffer when p.IsAuction != true && p.BestOfferEnabled && offer != null && offer.ProductId == p.Id && BuyingActivityRules.CanCheckoutOffer(offer, buyerId, true, now) => offer.AcceptedPrice,
            _ => null
        };
        return price.HasValue && AuctionRules.ValidAmount(price.Value) ? price : null;
    }
}
