using BusinessObjects.Models;

namespace BusinessObjects.Helpers;

public static class BuyingActivityRules
{
    public static string AuctionStatus(AuctionResult? result, int buyerId, int? leaderId,
        DateTime? end, DateTime now, bool available)
    {
        if (result != null)
        {
            if (result.Outcome == "Won" && result.WinnerId == buyerId)
                return result.OrderItemId.HasValue ? "OrderCreated" : "Won";
            return result.Outcome == "NoSale" ? "NoSale" : "Lost";
        }
        if (end.HasValue && end.Value <= now) return "Closing";
        if (!available || !end.HasValue) return "Unavailable";
        return leaderId == buyerId ? "Winning" : "Outbid";
    }

    public static string OfferStatus(Offer offer, DateTime now) => offer.OrderItemId.HasValue
        ? "OrderCreated"
        : OfferRules.ShouldExpire(offer.Status, offer.ExpiresAt, false, now) ? OfferRules.Expired : offer.Status;

    public static bool CanCheckoutAuction(AuctionResult? result, int buyerId, bool available) =>
        available && result?.Outcome == "Won" && result.WinnerId == buyerId &&
        result.FinalPrice is > 0 && !result.OrderItemId.HasValue;

    public static bool CanCheckoutOffer(Offer offer, int buyerId, bool available, DateTime now) =>
        available && offer.BuyerId == buyerId && offer.Status == OfferRules.Accepted &&
        offer.AcceptedPrice is > 0 && !offer.OrderItemId.HasValue && offer.ExpiresAt > now;
}

