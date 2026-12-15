using BusinessObjects.Helpers;
using Xunit;
namespace CloneEbay.Tests;
public class OfferRulesTests
{
    [Theory]
    [InlineData(1100, "Declined")]
    [InlineData(1199, "Declined")]
    [InlineData(1200, "Pending")]
    [InlineData(1250, "Pending")]
    [InlineData(1299, "Pending")]
    [InlineData(1300, "Accepted")]
    [InlineData(1400, "Accepted")]
    public void SellerThresholds(int amount, string expected) => Assert.Equal(expected, OfferRules.Decide(amount, 1300m, 1200m));
    [Fact] public void NoThresholdsMeansPending() => Assert.Equal("Pending", OfferRules.Decide(100m, null, null));
    [Fact]
    public void AmountMustBePositiveBelowListAndHaveTwoDecimals()
    {
        Assert.True(OfferRules.ValidAmount(1499.99m, 1500m));
        Assert.False(OfferRules.ValidAmount(1500m, 1500m));
        Assert.False(OfferRules.ValidAmount(1501m, 1500m));
        Assert.False(OfferRules.ValidAmount(0m, 1500m));
        Assert.False(OfferRules.ValidAmount(1.001m, 1500m));
    }
    [Fact]
    public void ExpiryAndWithdrawal()
    {
        var now = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc);
        Assert.Equal(now.AddHours(24), OfferRules.Deadline(now, "Pending"));
        Assert.Equal(now.AddDays(4), OfferRules.Deadline(now, "Accepted"));
        Assert.True(OfferRules.CanWithdraw("Pending", now.AddHours(1), false, now));
        Assert.False(OfferRules.CanWithdraw("Accepted", now.AddHours(1), false, now));
        Assert.False(OfferRules.IsActive("Pending", now, false, now));
        Assert.True(OfferRules.ShouldExpire("Accepted", now, false, now));
        Assert.False(OfferRules.ShouldExpire("Accepted", now, true, now));
        Assert.False(OfferRules.IsActive("Accepted", now.AddHours(1), true, now));
    }
}
