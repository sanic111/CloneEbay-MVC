namespace BusinessObjects.Models;

/// <summary>Table [Coupon]. Owner: Member 5. Add navigation properties here when you need them
/// (and configure the relationship in CloneEbayContext.OnModelCreating).</summary>
public class Coupon
{
    public int Id { get; set; }
    public string? Code { get; set; }
    public decimal? DiscountPercent { get; set; }
    public DateTime? StartDate { get; set; }
    public DateTime? EndDate { get; set; }
    public int? MaxUsage { get; set; }
    public int? ProductId { get; set; }
    public int UsedCount { get; set; }
}
