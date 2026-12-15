namespace BusinessObjects.Models;

/// <summary>Table [Store]. Buyers only READ it (store name / description shown on the product page).</summary>
public class Store
{
    public int Id { get; set; }
    public int? SellerId { get; set; }
    public string? StoreName { get; set; }
    public string? Description { get; set; }
    public string? BannerImageURL { get; set; }
}
