namespace Services.Integration;

/// <summary>SKELETON (Group 4). Wrap calls with RetryHelper.Execute(...) because the carrier API can fail.</summary>
public class SimulatedShippingProvider : IShippingProvider
{
    public ShipmentResult CreateShipment(int orderId, string? destinationCity)
        => throw new NotImplementedException("TODO (Group 4): create a fake tracking number");

    public string GetStatus(string trackingNumber)
        => throw new NotImplementedException("TODO (Group 4): return the delivery status");
}

/// <summary>SKELETON (Group 4): e.g. domestic / regional / international zones.</summary>
public class ZoneShippingFeeCalculator : IShippingFeeCalculator
{
    public decimal Calculate(string? country, string? state, string? city, decimal orderSubtotal)
        => throw new NotImplementedException("TODO (Group 4): shipping fee by region");
}
