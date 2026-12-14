namespace BusinessObjects.DTOs;

/// <summary>Captured at order creation, from trusted database values, not browser prices.</summary>
public sealed class OrderEmailSnapshot
{
    public int OrderId { get; set; }
    public DateTime OrderDateUtc { get; set; }
    public string Name { get; set; } = "";
    public string Street { get; set; } = "";
    public string? Street2 { get; set; }
    public string? City { get; set; }
    public string? State { get; set; }
    public string? PostalCode { get; set; }
    public string? Country { get; set; }
    public decimal Total { get; set; }
    public List<OrderEmailLine> Items { get; set; } = new();
}

public sealed class OrderEmailLine
{
    public string Title { get; set; } = "Item";
    public int Quantity { get; set; }
    public decimal UnitPrice { get; set; }
    public string PurchaseType { get; set; } = "FixedPrice";
}
