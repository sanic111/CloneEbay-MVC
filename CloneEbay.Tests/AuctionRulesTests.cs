using BusinessObjects.Helpers;
using BusinessObjects.Models;
using Xunit;

namespace CloneEbay.Tests;
public class AuctionRulesTests
{
    private static Bid B(int id, int buyer, decimal max) => new()
    { Id = id, BidderId = buyer, Amount = max, BidTime = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc).AddSeconds(id) };

    [Fact]
    public void FirstBidDoesNotExposeMaximum()
    {
        var s = AuctionRules.Calculate(75m, null, new[] { B(1, 10, 100m) });
        Assert.Equal(10, s.LeaderId); Assert.Equal(75m, s.CurrentPrice);
    }
    [Fact]
    public void ProxyBidUsesSecondHighestPlusIncrement()
    {
        var s = AuctionRules.Calculate(75m, null, new[] { B(1, 10, 100m), B(2, 20, 90m) });
        Assert.Equal(10, s.LeaderId); Assert.Equal(91m, s.CurrentPrice);
        s = AuctionRules.Calculate(75m, null, new[] { B(1, 10, 100m), B(2, 20, 90m), B(3, 20, 150m) });
        Assert.Equal(20, s.LeaderId); Assert.Equal(102.50m, s.CurrentPrice);
    }
    [Fact]
    public void EqualMaximumEarlierSubmissionWins()
    {
        var s = AuctionRules.Calculate(75m, null, new[] { B(2, 20, 100m), B(1, 10, 100m) });
        Assert.Equal(10, s.LeaderId); Assert.Equal(100m, s.CurrentPrice);
    }
    [Fact]
    public void WinnerNeverPaysAboveMaximum()
    {
        var s = AuctionRules.Calculate(75m, null, new[] { B(1, 10, 100m), B(2, 20, 99.50m) });
        Assert.Equal(100m, s.CurrentPrice);
    }
    [Fact]
    public void IncreasingOwnMaximumDoesNotBidAgainstSelf()
    {
        var s = AuctionRules.Calculate(75m, null, new[] { B(1, 10, 100m), B(2, 10, 200m) });
        Assert.Equal(75m, s.CurrentPrice); Assert.Equal(200m, s.LeaderMaximum);
        Assert.Equal(200.01m, AuctionRules.Minimum(75m, s, 200m, true));
    }
    [Fact]
    public void ReserveMustBeMetAndRaisesPriceWhenReached()
    {
        var s = AuctionRules.Calculate(75m, 120m, new[] { B(1, 10, 100m) });
        Assert.False(s.ReserveMet);
        s = AuctionRules.Calculate(75m, 120m, new[] { B(1, 10, 150m) });
        Assert.True(s.ReserveMet); Assert.Equal(120m, s.CurrentPrice);
    }
    [Fact]
    public void MinimumBidUsesPublicPriceAndIncrement()
    {
        var s = AuctionRules.Calculate(75m, null, new[] { B(1, 10, 100m), B(2, 20, 90m) });
        Assert.Equal(92m, AuctionRules.Minimum(75m, s, null, false));
    }
    [Fact]
    public void HistoryExcludesPrivateMaximumIncreases()
    {
        var h = AuctionRules.History(75m, null, new[] { B(1, 10, 100m), B(2, 10, 150m), B(3, 20, 90m) });
        Assert.Equal(2, h.Count); Assert.Equal(91m, h[0].CurrentPrice); Assert.Equal(75m, h[1].CurrentPrice);
    }
    [Theory]
    [InlineData("0.99", "0.05")]
    [InlineData("1", "0.25")]
    [InlineData("5", "0.50")]
    [InlineData("25", "1")]
    [InlineData("100", "2.50")]
    [InlineData("250", "5")]
    [InlineData("500", "10")]
    [InlineData("1000", "25")]
    [InlineData("2500", "50")]
    [InlineData("5000", "100")]
    public void IncrementBrackets(string price, string increment)
    {
        var c = System.Globalization.CultureInfo.InvariantCulture;
        Assert.Equal(decimal.Parse(increment, c), AuctionRules.Increment(decimal.Parse(price, c)));
    }
    [Fact]
    public void InvalidAmountsRejected()
    {
        Assert.False(AuctionRules.ValidAmount(0)); Assert.False(AuctionRules.ValidAmount(-1));
        Assert.False(AuctionRules.ValidAmount(1.001m)); Assert.False(AuctionRules.ValidAmount(100000000m));
    }
}
