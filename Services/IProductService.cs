using BusinessObjects.DTOs;
namespace Services;

public interface IProductService
{
    /// <summary>Cleans a query-string query (never trust it): paging, whitelisted modes, swapped ranges, VND -> USD.</summary>
    ProductListQuery Normalize(ProductListQuery query);
    PagedResult<ProductListItem> Search(ProductListQuery query);
    List<ProductListItem> GetLatest(int take);
    ProductDetail? GetDetail(int id);
    List<ProductListItem> GetRelated(ProductDetail product, int take = 4);
    /// <summary>"Explore related items" carousel of the product page.</summary>
    List<ProductListItem> GetExplore(ProductDetail product, int take = 10);
    /// <summary>"Find stores" of the Advanced search page.</summary>
    List<StoreItem> SearchStores(string? text, int take = 50);
}
