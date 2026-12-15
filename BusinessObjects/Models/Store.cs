namespace BusinessObjects.Models;

/// <summary>Table [Store]. Buyers only READ it (store name / description shown on the product page).</summary>
public class Store
{
    public int Id { get; set; }
    public int? SellerId { get; set; }
    public string? StoreName { get; set; }
    public string? Description { get; set; }
    public string? BannerImageURL { get; set; }
    // ---- columns added by database/07_product_detail_advanced_search.sql (seed / demo figures) ----
    public decimal? PositiveRate { get; set; }
    public int? FeedbackCount { get; set; }
    public int? ItemsSold { get; set; }
    public decimal? ShipCostRating { get; set; }
    public decimal? ShipSpeedRating { get; set; }
    public decimal? CommRating { get; set; }
    public int? RespondsWithinHours { get; set; }
}
