using BusinessObjects.Helpers;
using BusinessObjects.Models;
using Xunit;

namespace CloneEbay.Tests;
public class PurchaseRulesTests
{
    private static readonly DateTime Now = new(2026, 1, 1, 12, 0, 0, DateTimeKind.Utc);
    private static Product Auction() => new() { Id = 1, SellerId = 99, IsActive = true, IsAuction = true, Price = 75m, BuyItNowPrice = 180m, AuctionEndTime = Now.AddMinutes(1) };
    [Fact]
    public void HybridUsesBuyNowPriceAndRejectsBidsOrClosedListing()
    {
        var p = Auction();
        Assert.Equal(180m, PurchaseRules.ResolveSpecialPrice(p, PurchaseRules.AuctionBuyItNow, 5, 1, false, null, null, Now));
        Assert.Null(PurchaseRules.ResolveSpecialPrice(p, PurchaseRules.AuctionBuyItNow, 5, 1, true, null, null, Now));
        Assert.Null(PurchaseRules.ResolveSpecialPrice(p, PurchaseRules.AuctionBuyItNow, 5, 1, false, null, null, Now.AddMinutes(2)));
        Assert.Null(PurchaseRules.ResolveSpecialPrice(p, PurchaseRules.AuctionBuyItNow, 5, 0, false, null, null, Now));
    }
    [Fact]
    public void OnlyWinnerCanConsumeResultOnce()
    {
        var p = Auction(); p.AuctionEndTime = Now.AddMinutes(-1);
        var r = new AuctionResult { ProductId = 1, WinnerId = 5, FinalPrice = 102.50m, Outcome = "Won" };
        Assert.Equal(102.50m, PurchaseRules.ResolveSpecialPrice(p, PurchaseRules.AuctionWon, 5, 1, true, r, null, Now));
        Assert.Null(PurchaseRules.ResolveSpecialPrice(p, PurchaseRules.AuctionWon, 6, 1, true, r, null, Now));
        r.OrderItemId = 12;
        Assert.Null(PurchaseRules.ResolveSpecialPrice(p, PurchaseRules.AuctionWon, 5, 1, true, r, null, Now));
    }
    [Fact]
    public void AcceptedOfferUsesAgreedPriceAndChecksOwnerExpiryStockAndConsumption()
    {
        var p = new Product { Id = 1, SellerId = 99, IsActive = true, BestOfferEnabled = true, Price = 1500m };
        var o = new Offer { ProductId = 1, BuyerId = 5, Status = "Accepted", AcceptedPrice = 1300m, ExpiresAt = Now.AddHours(1) };
        decimal? Quote(int buyer = 5, int stock = 1) => PurchaseRules.ResolveSpecialPrice(p, PurchaseRules.BestOffer, buyer, stock, false, null, o, Now);
        Assert.Equal(1300m, Quote()); Assert.Null(Quote(6)); Assert.Null(Quote(stock: 0));
        o.OrderItemId = 12; Assert.Null(Quote()); o.OrderItemId = null;
        o.ExpiresAt = Now; Assert.Null(Quote()); o.ExpiresAt = Now.AddHours(1);
        o.Status = "Pending"; Assert.Null(Quote());
    }
    [Fact]
    public void RejectInvalidPurchaseSources()
    {
        Assert.False(PurchaseRules.ValidSource("Free", null));
        Assert.False(PurchaseRules.ValidSource(PurchaseRules.BestOffer, null));
        Assert.False(PurchaseRules.ValidSource(PurchaseRules.FixedPrice, 1));
        Assert.True(PurchaseRules.ValidSource(PurchaseRules.BestOffer, 1));
    }
}
