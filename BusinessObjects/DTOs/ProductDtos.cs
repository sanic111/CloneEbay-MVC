namespace BusinessObjects.DTOs;

/// <summary>Filter / sort / paging options of the product list (bound from the query string).</summary>
public class ProductListQuery
{
    public string? Keyword { get; set; }
    public int? CategoryId { get; set; }
    public decimal? MinPrice { get; set; }
    public decimal? MaxPrice { get; set; }
    /// <summary>newest (default) | price_asc | price_desc | title</summary>
    public string SortBy { get; set; } = "newest";
    public int Page { get; set; } = 1;
    public int PageSize { get; set; } = 12;
}

public class ProductListItem
{
    public int Id { get; set; }
    public string Title { get; set; } = "";
    public decimal Price { get; set; }
    public string ImageUrl { get; set; } = "";
    public int? CategoryId { get; set; }
    public string? CategoryName { get; set; }
    public string? SellerName { get; set; }
    public bool IsAuction { get; set; }
    public DateTime? AuctionEndTime { get; set; }
    public decimal? BuyItNowPrice { get; set; }
    public bool BestOfferEnabled { get; set; }
    public int BidCount { get; set; }
    public decimal? CurrentBid { get; set; }
    public bool AuctionClosed { get; set; }
    public double? AverageRating { get; set; }
    public int ReviewCount { get; set; }
    public int Stock { get; set; }
}

public class ReviewItem
{
    public int Id { get; set; }
    public string? ReviewerName { get; set; }
    public int Rating { get; set; }
    public string? Comment { get; set; }
    public DateTime? CreatedAt { get; set; }
}

public class ProductDetail
{
    public int Id { get; set; }
    public string Title { get; set; } = "";
    public string? Description { get; set; }
    public decimal Price { get; set; }
    public List<string> Images { get; set; } = new();
    public int? CategoryId { get; set; }
    public string? CategoryName { get; set; }
    public int? SellerId { get; set; }
    public string? SellerName { get; set; }
    public string? StoreName { get; set; }
    public string? StoreDescription { get; set; }
    public bool IsAuction { get; set; }
    public DateTime? AuctionEndTime { get; set; }
    public decimal? BuyItNowPrice { get; set; }
    public bool BestOfferEnabled { get; set; }
    public int BidCount { get; set; }
    public decimal? CurrentBid { get; set; }
    public bool AuctionClosed { get; set; }
    public int Stock { get; set; }
    public double? AverageRating { get; set; }
    public int ReviewCount { get; set; }
    public List<ReviewItem> Reviews { get; set; } = new();
}

public class CategoryItem
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public int ProductCount { get; set; }
    /// <summary>Image of the newest visible product of the category (used by the home page tiles).</summary>
    public string ImageUrl { get; set; } = "";
}
