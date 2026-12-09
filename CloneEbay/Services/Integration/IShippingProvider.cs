namespace Services.Integration;

public class ShipmentResult
{
    public bool Success { get; set; }
    public string? TrackingNumber { get; set; }
    public string? Carrier { get; set; }
    public DateTime? EstimatedArrival { get; set; }
    public string? ErrorMessage { get; set; }
}

/// <summary>Simulated carrier API: create a tracking number, read / update the delivery status.</summary>
public interface IShippingProvider
{
    ShipmentResult CreateShipment(int orderId, string? destinationCity);
    string GetStatus(string trackingNumber);
}

/// <summary>Shipping fee by region (simple simulated rule).</summary>
public interface IShippingFeeCalculator
{
    decimal Calculate(string? country, string? state, string? city, decimal orderSubtotal);
}
