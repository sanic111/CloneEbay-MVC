using BusinessObjects.DTOs;
using Repositories;

namespace Services;

/// <summary>Member 2: product list and product detail.</summary>
public class ProductService : IProductService
{
    public const int DefaultPageSize = 12;
    public const int MaxPageSize = 48;

    private static readonly HashSet<string> SortModes = new() { "newest", "price_asc", "price_desc", "title" };

    private readonly IProductRepository _products;

    public ProductService(IProductRepository products)
    {
        _products = products;
    }

    /// <summary>Normalizes user input (never trust the query string) and asks the repository for one page.</summary>
    public PagedResult<ProductListItem> Search(ProductListQuery query)
    {
        var q = new ProductListQuery
        {
            Keyword = string.IsNullOrWhiteSpace(query.Keyword) ? null : query.Keyword.Trim(),
            CategoryId = query.CategoryId > 0 ? query.CategoryId : null,
            MinPrice = query.MinPrice is >= 0 ? query.MinPrice : null,
            MaxPrice = query.MaxPrice is >= 0 ? query.MaxPrice : null,
            SortBy = SortModes.Contains(query.SortBy ?? "") ? query.SortBy! : "newest",
            Page = query.Page < 1 ? 1 : query.Page,
            PageSize = query.PageSize <= 0 ? DefaultPageSize : Math.Min(query.PageSize, MaxPageSize)
        };

        if (q.Keyword != null && q.Keyword.Length > 100) q.Keyword = q.Keyword.Substring(0, 100);

        if (q.MinPrice.HasValue && q.MaxPrice.HasValue && q.MinPrice > q.MaxPrice)
            (q.MinPrice, q.MaxPrice) = (q.MaxPrice, q.MinPrice);

        return _products.Search(q);
    }

    public List<ProductListItem> GetLatest(int take) => _products.GetLatest(Math.Clamp(take, 1, 24));

    public ProductDetail? GetDetail(int id) => id <= 0 ? null : _products.GetDetail(id);

    public List<ProductListItem> GetRelated(ProductDetail product, int take = 4) =>
        _products.GetRelated(product.Id, product.CategoryId, Math.Clamp(take, 1, 12));
}
