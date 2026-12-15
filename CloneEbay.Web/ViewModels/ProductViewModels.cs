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
    public List<ProductListItem> Related { get; set; } = new();
    public bool CanReview { get; set; }
}

public class HomeViewModel
{
    public List<CategoryItem> Categories { get; set; } = new();
    public List<ProductListItem> Latest { get; set; } = new();
}
