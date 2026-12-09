namespace Services.Integration;

public class PaymentGatewayRequest
{
    public int OrderId { get; set; }
    public decimal Amount { get; set; }
    public string Currency { get; set; } = "USD";
    public string? BuyerEmail { get; set; }
}

public class PaymentGatewayResult
{
    public bool Success { get; set; }
    /// <summary>Always log this id together with the order id.</summary>
    public string? TransactionId { get; set; }
    public string? ErrorMessage { get; set; }
}

/// <summary>Plug-in contract (Member 4): add a new payment method by adding one class and registering it in DependencyInjection.cs.</summary>
public interface IPaymentGateway
{
    /// <summary>Value stored in Payment.Method, e.g. "PayPal" or "COD".</summary>
    string Name { get; }
    PaymentGatewayResult Charge(PaymentGatewayRequest request);
}
