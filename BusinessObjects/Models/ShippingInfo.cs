namespace BusinessObjects.Models;

/// <summary>Table [ShippingInfo]. Owner: Member 4. Add navigation properties here when you need them
/// (and configure the relationship in CloneEbayContext.OnModelCreating).</summary>
public class ShippingInfo
{
    public int Id { get; set; }
    public int? OrderId { get; set; }
    public string? Carrier { get; set; }
    public string? TrackingNumber { get; set; }
    public string? Status { get; set; }
    public DateTime? EstimatedArrival { get; set; }
}
