using BusinessObjects.DTOs;
namespace CloneEbay.Web.ViewModels;

public class ProductListViewModel
{
    public ProductListQuery Query { get; set; } = new();
    public PagedResult<ProductListItem> Result { get; set; } = new();
    public List<CategoryItem> Categories { get; set; } = new();
}

public class ProductDetailViewModel
{
    public ProductDetail Product { get; set; } = new();
    /// <summary>"Similar items" (same category).</summary>
    public List<ProductListItem> Related { get; set; } = new();
    /// <summary>"Explore related items".</summary>
    public List<ProductListItem> Explore { get; set; } = new();
}

public class AdvancedSearchViewModel
{
    public ProductListQuery Query { get; set; } = new();
    /// <summary>find | seller | item | stores | findstores</summary>
    public string Mode { get; set; } = "find";
    public List<CategoryItem> Categories { get; set; } = new();
    public IReadOnlyList<(string Code, string Name)> Countries { get; set; } = Array.Empty<(string, string)>();
}

public class StoreSearchViewModel
{
    public string? Text { get; set; }
    public List<StoreItem> Stores { get; set; } = new();
}

public class HomeViewModel
{
    public List<CategoryItem> Categories { get; set; } = new();
    public List<ProductListItem> Latest { get; set; } = new();
}
