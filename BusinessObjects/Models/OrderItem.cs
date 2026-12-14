namespace BusinessObjects.Models;

/// <summary>Table [OrderItem]. Owner: Member 3. Add navigation properties here when you need them
/// (and configure the relationship in CloneEbayContext.OnModelCreating).</summary>
public class OrderItem
{
    public int Id { get; set; }
    public int? OrderId { get; set; }
    public int? ProductId { get; set; }
    public int? Quantity { get; set; }
    public decimal? UnitPrice { get; set; }
    public string PurchaseType { get; set; } = "FixedPrice";
}
