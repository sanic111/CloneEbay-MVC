using BusinessObjects.DTOs;

namespace CloneEbay.Web.ViewModels;

/// <summary>A row of rounded category tiles (home page).</summary>
public class CategoryTilesViewModel
{
    public string Title { get; set; } = "";
    public List<CategoryItem> Items { get; set; } = new();
    /// <summary>Adds a last tile "All products".</summary>
    public bool ShowAllTile { get; set; }
}
