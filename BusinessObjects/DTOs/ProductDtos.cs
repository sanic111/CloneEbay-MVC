using BusinessObjects.Helpers;

namespace BusinessObjects.DTOs;

/// <summary>Filter / sort / paging options of the product list (bound from the query string).
/// The first block is the simple filter; everything below it comes from the Advanced search page.</summary>
public class ProductListQuery
{
    public string? Keyword { get; set; }
    public int? CategoryId { get; set; }
    public decimal? MinPrice { get; set; }
    public decimal? MaxPrice { get; set; }
    /// <summary>newest (default) | best | ending | price_asc | price_desc | shipprice_asc | shipprice_desc | title</summary>
    public string SortBy { get; set; } = "newest";
    public int Page { get; set; } = 1;
    public int PageSize { get; set; } = 12;

    // ---------------- Advanced search ----------------
    /// <summary>all (all words, any order) | any (any words) | exact (exact words, exact order) | exactany (exact words, any order)</summary>
    public string KeywordMode { get; set; } = "all";
    public string? Exclude { get; set; }
    /// <summary>Also look in the description.</summary>
    public bool InDescription { get; set; }
    public bool Completed { get; set; }
    public bool SoldOnly { get; set; }
    public bool PriceEnabled { get; set; }
    /// <summary>Advanced search shows prices in VND; converted to MinPrice / MaxPrice by the service.</summary>
    public decimal? MinPriceVnd { get; set; }
    public decimal? MaxPriceVnd { get; set; }
    /// <summary>offers | auction | buynow | classified</summary>
    public string? Format { get; set; }
    /// <summary>new | used | unspecified</summary>
    public string? Condition { get; set; }
    public bool FreeReturns { get; set; }
    public bool ReturnsAccepted { get; set; }
    public bool AuthorizedSeller { get; set; }
    public bool Deals { get; set; }
    public bool SaleItems { get; set; }
    public bool Lots { get; set; }
    public bool Charity { get; set; }
    public bool AuthGuarantee { get; set; }
    public bool EndingEnabled { get; set; }
    /// <summary>within | more</summary>
    public string EndingOp { get; set; } = "within";
    public int EndingHours { get; set; } = 2;
    public bool BidsEnabled { get; set; }
    public int? MinBids { get; set; }
    public int? MaxBids { get; set; }
    public bool QtyEnabled { get; set; }
    public int? MinQty { get; set; }
    public int? MaxQty { get; set; }
    public bool FreeShipping { get; set; }
    public bool LocalPickup { get; set; }
    /// <summary>default | us | na | ww | located | available</summary>
    public string Location { get; set; } = "default";
    public string? LocatedIn { get; set; }
    public string? AvailableTo { get; set; }
    public bool SellersEnabled { get; set; }
    /// <summary>include | exclude</summary>
    public string SellerMode { get; set; } = "include";
    /// <summary>Seller user names or store names separated by comma or space.</summary>
    public string? Sellers { get; set; }
    public int? SellerId { get; set; }
    /// <summary>Only items of stores whose name contains this text ("Items in stores").</summary>
    public string? Store { get; set; }
    /// <summary>gallery (default grid) | list</summary>
    public string View { get; set; } = "gallery";

    /// <summary>True when any option of the Advanced search page is in use (used to show the "Modify search" bar).</summary>
    public bool IsAdvanced =>
        KeywordMode != "all" || !string.IsNullOrWhiteSpace(Exclude) || InDescription || Completed || SoldOnly ||
        MinPriceVnd.HasValue || MaxPriceVnd.HasValue || !string.IsNullOrEmpty(Format) || !string.IsNullOrEmpty(Condition) ||
        FreeReturns || ReturnsAccepted || AuthorizedSeller || Deals || SaleItems || Lots || Charity || AuthGuarantee ||
        EndingEnabled || BidsEnabled || QtyEnabled || FreeShipping || LocalPickup || (Location != "default" && !string.IsNullOrEmpty(Location)) ||
        SellersEnabled || SellerId.HasValue || !string.IsNullOrWhiteSpace(Store);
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
    public int? SellerId { get; set; }
    public string? StoreName { get; set; }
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
    public string? ItemCondition { get; set; }
    public string? Brand { get; set; }
    public decimal? ListPrice { get; set; }
    public bool FreeShipping { get; set; }
    public decimal? ShippingCost { get; set; }
    public bool AuthorizedSeller { get; set; }
    public bool HasVariants { get; set; }
    public int SoldCount { get; set; }
    public string? ItemLocation { get; set; }

    public bool OnSale => ListPrice.HasValue && ListPrice.Value > Price;
    public int PercentOff => OnSale ? (int)Math.Round((ListPrice!.Value - Price) / ListPrice.Value * 100m) : 0;
}

public class ReviewItem
{
    public int Id { get; set; }
    public string? ReviewerName { get; set; }
    /// <summary>"j***e" - feedback shows masked names.</summary>
    public string MaskedName { get; set; } = "";
    /// <summary>How many reviews this buyer wrote (shown like eBay's feedback score).</summary>
    public int ReviewerScore { get; set; }
    public int Rating { get; set; }
    public string? Comment { get; set; }
    public DateTime? CreatedAt { get; set; }
    public int? ProductId { get; set; }

    /// <summary>4-5 stars = positive, 3 = neutral, 1-2 = negative.</summary>
    public string Sentiment => Rating >= 4 ? "positive" : Rating == 3 ? "neutral" : "negative";
}

public class CouponInfo
{
    public string Code { get; set; } = "";
    public decimal Percent { get; set; }
    public DateTime? EndDate { get; set; }
}

public class SellerCategory
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
}

public class SellerProfile
{
    public int? Id { get; set; }
    /// <summary>Store name, or the user name when the seller has no store.</summary>
    public string DisplayName { get; set; } = "";
    public string? UserName { get; set; }
    public string? StoreName { get; set; }
    public string? StoreDescription { get; set; }
    public DateTime? Joined { get; set; }
    public decimal PositiveRate { get; set; }
    public int FeedbackCount { get; set; }
    public int ItemsSold { get; set; }
    public int? RespondsWithinHours { get; set; }
    public decimal AccurateRating { get; set; }
    public decimal ShipCostRating { get; set; }
    public decimal ShipSpeedRating { get; set; }
    public decimal CommRating { get; set; }
    public List<SellerCategory> Categories { get; set; } = new();
    /// <summary>A few other items of the seller (thumbnails of the "Find similar items from ..." bar).</summary>
    public List<ProductListItem> OtherItems { get; set; } = new();
    public bool TopRated => PositiveRate >= 98m && FeedbackCount >= 100;
}

public class ProductDetail
{
    public int Id { get; set; }
    public string Title { get; set; } = "";
    public string? Subtitle { get; set; }
    public string? Description { get; set; }
    public decimal Price { get; set; }
    public decimal? ListPrice { get; set; }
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

    // ---- listing attributes (script 07) ----
    public string? ItemCondition { get; set; }
    public string? Brand { get; set; }
    public Dictionary<string, List<string>> Variants { get; set; } = new();
    public List<KeyValuePair<string, string>> ItemSpecifics { get; set; } = new();
    public string? ItemLocation { get; set; }
    public string? ItemCountry { get; set; }
    public string ShipsTo { get; set; } = ShippingRules.Worldwide;
    public decimal? ShippingCost { get; set; }
    public bool FreeShipping { get; set; }
    public bool LocalPickup { get; set; }
    public bool ReturnsAccepted { get; set; }
    public bool FreeReturns { get; set; }
    public int? ReturnDays { get; set; }
    public bool AuthorizedSeller { get; set; }
    public bool AuthenticityGuarantee { get; set; }
    public bool BenefitsCharity { get; set; }
    public int SoldCount { get; set; }
    public int SoldToday { get; set; }
    public int WatchCount { get; set; }
    public DateTime? CreatedAt { get; set; }

    public SellerProfile Seller { get; set; } = new();
    public CouponInfo? Coupon { get; set; }
    /// <summary>Feedback left on any item of the same seller (the "All items" tab).</summary>
    public List<ReviewItem> AllFeedback { get; set; } = new();
    public int AllFeedbackCount { get; set; }

    public bool OnSale => ListPrice.HasValue && ListPrice.Value > Price;
    public int PercentOff => OnSale ? (int)Math.Round((ListPrice!.Value - Price) / ListPrice.Value * 100m) : 0;
}

public class CategoryItem
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public int ProductCount { get; set; }
    /// <summary>Image of the newest visible product of the category (used by the home page tiles).</summary>
    public string ImageUrl { get; set; } = "";
}

/// <summary>A seller's store (result of "Find stores").</summary>
public class StoreItem
{
    public int SellerId { get; set; }
    public string StoreName { get; set; } = "";
    public string? Description { get; set; }
    public int ItemCount { get; set; }
}
