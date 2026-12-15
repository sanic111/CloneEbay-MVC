using BusinessObjects.DTOs;
using BusinessObjects.Helpers;
using Services;
using Xunit;

namespace CloneEbay.Tests;

public class AdvancedSearchTests
{
    private readonly FakeProductRepository _repo = new();
    private readonly ProductService _service;

    public AdvancedSearchTests() => _service = new ProductService(_repo);

    [Fact]
    public void Normalize_ConvertsVndPriceRangeToUsd_WhenEnabled()
    {
        var q = _service.Normalize(new ProductListQuery { PriceEnabled = true, MinPriceVnd = 782340m, MaxPriceVnd = 2607800m });

        Assert.Equal(30m, q.MinPrice);
        Assert.Equal(100m, q.MaxPrice);
    }

    [Fact]
    public void Normalize_IgnoresVndPrice_WhenCheckboxIsOff()
    {
        var q = _service.Normalize(new ProductListQuery { PriceEnabled = false, MinPriceVnd = 782340m });

        Assert.Null(q.MinPrice);
    }

    [Fact]
    public void Normalize_FallsBackForUnknownModesAndLocations()
    {
        var q = _service.Normalize(new ProductListQuery
        {
            KeywordMode = "x", Format = "free", Condition = "broken", Location = "moon", SellerMode = "??", View = "grid",
            LocatedIn = "USA", AvailableTo = "vn", EndingOp = "later", EndingHours = -3
        });

        Assert.Equal("all", q.KeywordMode);
        Assert.Null(q.Format);
        Assert.Null(q.Condition);
        Assert.Equal("default", q.Location);
        Assert.Equal("include", q.SellerMode);
        Assert.Equal("gallery", q.View);
        Assert.Null(q.LocatedIn);          // not a 2-letter code
        Assert.Equal("VN", q.AvailableTo); // normalized to upper case
        Assert.Equal("within", q.EndingOp);
        Assert.Equal(2, q.EndingHours);
    }

    [Fact]
    public void Normalize_SwapsReversedBidAndQuantityRanges_AndDropsNegatives()
    {
        var q = _service.Normalize(new ProductListQuery { MinBids = 9, MaxBids = 2, MinQty = -1, MaxQty = 5 });

        Assert.Equal(2, q.MinBids);
        Assert.Equal(9, q.MaxBids);
        Assert.Null(q.MinQty);
        Assert.Equal(5, q.MaxQty);
    }

    [Fact]
    public void Search_AllowsUpTo200ResultsPerPage()
    {
        _service.Search(new ProductListQuery { PageSize = 200 });
        Assert.Equal(200, _repo.LastQuery!.PageSize);

        _service.Search(new ProductListQuery { PageSize = 5000 });
        Assert.Equal(ProductService.MaxPageSize, _repo.LastQuery!.PageSize);
    }

    [Fact]
    public void IsAdvanced_IsFalseForTheSimpleFilter_AndTrueWhenAnOptionIsUsed()
    {
        Assert.False(new ProductListQuery { Keyword = "camera", MinPrice = 1 }.IsAdvanced);
        Assert.True(new ProductListQuery { FreeShipping = true }.IsAdvanced);
        Assert.True(new ProductListQuery { SellerId = 3 }.IsAdvanced);
    }

    [Theory]
    [InlineData("100000000015", true, 15)]
    [InlineData("100,000,000,015", true, 15)]
    [InlineData("15", true, 15)]
    [InlineData("15", false, 0)]
    [InlineData("abc", true, 0)]
    [InlineData("100000000000", true, 0)]
    public void ItemNumber_RoundTripsProductIds(string text, bool allowPlain, int expected)
    {
        var ok = ItemNumber.TryParse(text, allowPlain, out var id);

        Assert.Equal(expected > 0, ok);
        Assert.Equal(expected, id);
        Assert.Equal(100000000015L, ItemNumber.Format(15));
    }

    [Fact]
    public void ShippingRules_WorldwideOrListedCountries()
    {
        Assert.True(ShippingRules.ShipsTo("Worldwide", "VN"));
        Assert.True(ShippingRules.ShipsTo("US,VN", "vn"));
        Assert.False(ShippingRules.ShipsTo("US,CA", "VN"));
    }

    [Fact]
    public void Currency_MatchesTheReferencePage()
    {
        Assert.Equal("782,340.00", CurrencyHelper.Vnd(30m));
        Assert.Equal(30m, CurrencyHelper.ToUsd(782340m));
    }

    [Fact]
    public void TextHelper_MasksNamesAndSplitsWords()
    {
        Assert.Equal("j***e", TextHelper.MaskName("johndoe"));
        Assert.Equal("TS", TextHelper.Initials("Tech Seller"));
        Assert.Equal(new[] { "a", "b", "c" }, TextHelper.Words("a, b  c;a"));
    }
}
