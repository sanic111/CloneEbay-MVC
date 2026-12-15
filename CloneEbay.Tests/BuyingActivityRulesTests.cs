using BusinessObjects.Helpers;
using BusinessObjects.Models;
using Xunit;

namespace CloneEbay.Tests;
public sealed class BuyingActivityRulesTests
{
    private static readonly DateTime Now = new(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc);
    [Fact]
    public void OpenAuctionShowsOwnStandingAndClosingNeverPretendsToBeWon()
    {
        Assert.Equal("Winning", BuyingActivityRules.AuctionStatus(null, 1, 1, Now.AddMinutes(1), Now, true));
        Assert.Equal("Outbid", BuyingActivityRules.AuctionStatus(null, 2, 1, Now.AddMinutes(1), Now, true));
        Assert.Equal("Closing", BuyingActivityRules.AuctionStatus(null, 1, 1, Now, Now, true));
        Assert.Equal("Unavailable", BuyingActivityRules.AuctionStatus(null, 1, 1, Now.AddMinutes(1), Now, false));
    }
    [Fact]
    public void OnlyConfirmedWinnerCanCheckoutOnce()
    {
        var result = new AuctionResult { WinnerId = 1, FinalPrice = 102.50m, Outcome = "Won" };
        Assert.Equal("Won", BuyingActivityRules.AuctionStatus(result, 1, 1, Now, Now, true));
        Assert.Equal("Lost", BuyingActivityRules.AuctionStatus(result, 2, 1, Now, Now, true));
        Assert.True(BuyingActivityRules.CanCheckoutAuction(result, 1, true));
        Assert.False(BuyingActivityRules.CanCheckoutAuction(result, 2, true));
        Assert.False(BuyingActivityRules.CanCheckoutAuction(result, 1, false));
        result.OrderItemId = 12;
        Assert.False(BuyingActivityRules.CanCheckoutAuction(result, 1, true));
        Assert.Equal("OrderCreated", BuyingActivityRules.AuctionStatus(result, 1, 1, Now, Now, false));
    }
    [Fact]
    public void NoSaleIsNotAWin()
    {
        var result = new AuctionResult { Outcome = "NoSale" };
        Assert.Equal("NoSale", BuyingActivityRules.AuctionStatus(result, 1, 1, Now, Now, true));
        Assert.False(BuyingActivityRules.CanCheckoutAuction(result, 1, true));
    }
    [Fact]
    public void OfferCheckoutRequiresOwnerAcceptanceStockAndUnexpiredOffer()
    {
        var offer = new Offer { BuyerId = 1, Status = "Accepted", AcceptedPrice = 1300m, ExpiresAt = Now.AddDays(1) };
        Assert.True(BuyingActivityRules.CanCheckoutOffer(offer, 1, true, Now));
        Assert.False(BuyingActivityRules.CanCheckoutOffer(offer, 2, true, Now));
        Assert.False(BuyingActivityRules.CanCheckoutOffer(offer, 1, false, Now));
        Assert.False(BuyingActivityRules.CanCheckoutOffer(offer, 1, true, Now.AddDays(1)));
        Assert.Equal("Expired", BuyingActivityRules.OfferStatus(offer, Now.AddDays(1)));
        offer.OrderItemId = 10;
        Assert.Equal("OrderCreated", BuyingActivityRules.OfferStatus(offer, Now.AddDays(2)));
        Assert.False(BuyingActivityRules.CanCheckoutOffer(offer, 1, true, Now));
    }
}
