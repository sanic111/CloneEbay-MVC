using BusinessObjects.DTOs;
using Services;
using Xunit;

namespace CloneEbay.Tests;

public class ProductServiceTests
{
    private readonly FakeProductRepository _repo = new();
    private readonly ProductService _service;

    public ProductServiceTests()
    {
        _service = new ProductService(_repo);
    }

    [Fact]
    public void Search_NormalizesPaging()
    {
        _service.Search(new ProductListQuery { Page = -5, PageSize = 100000 });

        Assert.Equal(1, _repo.LastQuery!.Page);
        Assert.Equal(ProductService.MaxPageSize, _repo.LastQuery.PageSize);
    }

    [Fact]
    public void Search_SwapsReversedPriceRange()
    {
        _service.Search(new ProductListQuery { MinPrice = 500, MaxPrice = 100 });

        Assert.Equal(100, _repo.LastQuery!.MinPrice);
        Assert.Equal(500, _repo.LastQuery.MaxPrice);
    }

    [Fact]
    public void Search_UnknownSortFallsBackToNewest_AndNegativePriceIsDropped()
    {
        _service.Search(new ProductListQuery { SortBy = "DROP TABLE", MinPrice = -3, Keyword = "   " });

        Assert.Equal("newest", _repo.LastQuery!.SortBy);
        Assert.Null(_repo.LastQuery.MinPrice);
        Assert.Null(_repo.LastQuery.Keyword);
    }
}
