using BusinessObjects.DTOs;
using BusinessObjects.Helpers;
using Repositories;
namespace Services;

/// <summary>Member 2: product list and product detail. Also normalizes the Advanced search options.</summary>
public class ProductService : IProductService
{
    public const int DefaultPageSize = 12;
    public const int MaxPageSize = 200;
    private static readonly HashSet<string> SortModes = new()
    {
        "newest", "best", "ending", "price_asc", "price_desc", "shipprice_asc", "shipprice_desc", "title"
    };
    private static readonly HashSet<string> KeywordModes = new() { "all", "any", "exact", "exactany" };
    private static readonly HashSet<string> Formats = new() { "offers", "auction", "buynow", "classified" };
    private static readonly HashSet<string> Conditions = new() { "new", "used", "unspecified" };
    private static readonly HashSet<string> Locations = new() { "default", "us", "na", "ww", "located", "available" };

    private readonly IProductRepository _products;

    public ProductService(IProductRepository products)
    {
        _products = products;
    }

    private static string? Clean(string? text, int max)
    {
        if (string.IsNullOrWhiteSpace(text)) return null;
        var t = text.Trim();
        return t.Length > max ? t.Substring(0, max) : t;
    }

    private static string? Country(string? code)
    {
        var c = (code ?? "").Trim().ToUpperInvariant();
        return c.Length == 2 && c.All(char.IsAsciiLetter) ? c : null;
    }

    private static int? NonNegative(int? v) => v is >= 0 ? v : null;

    public ProductListQuery Normalize(ProductListQuery query)
    {
        var q = new ProductListQuery
        {
            Keyword = Clean(query.Keyword, 100),
            CategoryId = query.CategoryId > 0 ? query.CategoryId : null,
            MinPrice = query.MinPrice is >= 0 ? query.MinPrice : null,
            MaxPrice = query.MaxPrice is >= 0 ? query.MaxPrice : null,
            SortBy = SortModes.Contains(query.SortBy ?? "") ? query.SortBy! : "newest",
            Page = query.Page < 1 ? 1 : query.Page,
            PageSize = query.PageSize <= 0 ? DefaultPageSize : Math.Min(query.PageSize, MaxPageSize),

            KeywordMode = KeywordModes.Contains(query.KeywordMode ?? "") ? query.KeywordMode! : "all",
            Exclude = Clean(query.Exclude, 100),
            InDescription = query.InDescription,
            Completed = query.Completed,
            SoldOnly = query.SoldOnly,
            PriceEnabled = query.PriceEnabled,
            MinPriceVnd = query.MinPriceVnd is >= 0 ? query.MinPriceVnd : null,
            MaxPriceVnd = query.MaxPriceVnd is >= 0 ? query.MaxPriceVnd : null,
            Format = Formats.Contains(query.Format ?? "") ? query.Format : null,
            Condition = Conditions.Contains(query.Condition ?? "") ? query.Condition : null,
            FreeReturns = query.FreeReturns,
            ReturnsAccepted = query.ReturnsAccepted,
            AuthorizedSeller = query.AuthorizedSeller,
            Deals = query.Deals,
            SaleItems = query.SaleItems,
            Lots = query.Lots,
            Charity = query.Charity,
            AuthGuarantee = query.AuthGuarantee,
            EndingEnabled = query.EndingEnabled,
            EndingOp = query.EndingOp == "more" ? "more" : "within",
            EndingHours = Math.Clamp(query.EndingHours <= 0 ? 2 : query.EndingHours, 1, 720),
            BidsEnabled = query.BidsEnabled,
            MinBids = NonNegative(query.MinBids),
            MaxBids = NonNegative(query.MaxBids),
            QtyEnabled = query.QtyEnabled,
            MinQty = NonNegative(query.MinQty),
            MaxQty = NonNegative(query.MaxQty),
            FreeShipping = query.FreeShipping,
            LocalPickup = query.LocalPickup,
            Location = Locations.Contains(query.Location ?? "") ? query.Location! : "default",
            LocatedIn = Country(query.LocatedIn),
            AvailableTo = Country(query.AvailableTo),
            SellersEnabled = query.SellersEnabled,
            SellerMode = query.SellerMode == "exclude" ? "exclude" : "include",
            Sellers = Clean(query.Sellers, 200),
            SellerId = query.SellerId > 0 ? query.SellerId : null,
            Store = Clean(query.Store, 100),
            View = query.View == "list" ? "list" : "gallery"
        };

        // Advanced search shows prices in VND: convert to the stored currency (USD).
        if (q.PriceEnabled && (q.MinPriceVnd.HasValue || q.MaxPriceVnd.HasValue))
        {
            q.MinPrice = q.MinPriceVnd.HasValue ? CurrencyHelper.ToUsd(q.MinPriceVnd.Value) : null;
            q.MaxPrice = q.MaxPriceVnd.HasValue ? CurrencyHelper.ToUsd(q.MaxPriceVnd.Value) : null;
        }
        if (q.MinPrice.HasValue && q.MaxPrice.HasValue && q.MinPrice > q.MaxPrice)
            (q.MinPrice, q.MaxPrice) = (q.MaxPrice, q.MinPrice);
        if (q.MinBids.HasValue && q.MaxBids.HasValue && q.MinBids > q.MaxBids) (q.MinBids, q.MaxBids) = (q.MaxBids, q.MinBids);
        if (q.MinQty.HasValue && q.MaxQty.HasValue && q.MinQty > q.MaxQty) (q.MinQty, q.MaxQty) = (q.MaxQty, q.MinQty);
        return q;
    }

    /// <summary>Normalizes user input (never trust the query string) and asks the repository for one page.</summary>
    public PagedResult<ProductListItem> Search(ProductListQuery query) => _products.Search(Normalize(query));

    public List<ProductListItem> GetLatest(int take) => _products.GetLatest(Math.Clamp(take, 1, 24));
    public ProductDetail? GetDetail(int id) => id <= 0 ? null : _products.GetDetail(id);
    public List<ProductListItem> GetRelated(ProductDetail product, int take = 4) =>
        _products.GetRelated(product.Id, product.CategoryId, Math.Clamp(take, 1, 12));
    public List<ProductListItem> GetExplore(ProductDetail product, int take = 10) =>
        _products.GetExplore(product.Id, product.CategoryId, Math.Clamp(take, 1, 20));
    public List<StoreItem> SearchStores(string? text, int take = 50) =>
        _products.SearchStores(Clean(text, 100), Math.Clamp(take, 1, 100));
}
