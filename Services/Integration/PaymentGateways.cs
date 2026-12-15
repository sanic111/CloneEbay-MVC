using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Abstractions;

namespace Services.Integration;

/// <summary>Simulated PayPal gateway (Member 4). Answers immediately (&lt;= 2 s) and logs the transaction id.</summary>
public class SimulatedPayPalGateway : IPaymentGateway
{
    private readonly ILogger<SimulatedPayPalGateway> _logger;

    public SimulatedPayPalGateway(ILogger<SimulatedPayPalGateway>? logger = null)
    {
        _logger = logger ?? NullLogger<SimulatedPayPalGateway>.Instance;
    }

    public string Name => "PayPal";

    public PaymentGatewayResult Charge(PaymentGatewayRequest request)
    {
        if (request.OrderId <= 0 || request.Amount <= 0)
            return new PaymentGatewayResult { Success = false, ErrorMessage = "Invalid order or amount." };

        var transactionId = $"PP-{DateTime.UtcNow:yyyyMMddHHmmss}-{Guid.NewGuid().ToString("N")[..8].ToUpperInvariant()}";
        _logger.LogInformation("PayPal payment authorized for OrderId={OrderId}, Amount={Amount}, TransactionId={TransactionId}",
            request.OrderId, request.Amount, transactionId);

        return new PaymentGatewayResult
        {
            Success = true,
            TransactionId = transactionId
        };
    }
}

/// <summary>Cash on delivery gateway (Member 4) - payment stays "Pending" until the order is delivered.</summary>
public class CashOnDeliveryGateway : IPaymentGateway
{
    private readonly ILogger<CashOnDeliveryGateway> _logger;

    public CashOnDeliveryGateway(ILogger<CashOnDeliveryGateway>? logger = null)
    {
        _logger = logger ?? NullLogger<CashOnDeliveryGateway>.Instance;
    }

    public string Name => "COD";

    public PaymentGatewayResult Charge(PaymentGatewayRequest request)
    {
        if (request.OrderId <= 0 || request.Amount <= 0)
            return new PaymentGatewayResult { Success = false, ErrorMessage = "Invalid order or amount." };

        var transactionId = $"COD-{DateTime.UtcNow:yyyyMMddHHmmss}-{Guid.NewGuid().ToString("N")[..8].ToUpperInvariant()}";
        _logger.LogInformation("COD payment registered for OrderId={OrderId}, Amount={Amount}, TransactionId={TransactionId}",
            request.OrderId, request.Amount, transactionId);

        return new PaymentGatewayResult
        {
            Success = true,
            TransactionId = transactionId
        };
    }
}
