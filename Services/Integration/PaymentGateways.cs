namespace Services.Integration;

/// <summary>SKELETON (Member 4): simulated PayPal. Must answer in &lt;= 2 s and log the transaction id.</summary>
public class SimulatedPayPalGateway : IPaymentGateway
{
    public string Name => "PayPal";

    public PaymentGatewayResult Charge(PaymentGatewayRequest request)
        => throw new NotImplementedException("TODO (Member 4): simulate a PayPal payment");
}

/// <summary>SKELETON (Member 4): cash on delivery - payment is marked "Pending" until the order is delivered.</summary>
public class CashOnDeliveryGateway : IPaymentGateway
{
    public string Name => "COD";

    public PaymentGatewayResult Charge(PaymentGatewayRequest request)
        => throw new NotImplementedException("TODO (Member 4): implement COD");
}
