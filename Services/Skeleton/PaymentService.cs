using BusinessObjects.DTOs;
using BusinessObjects.Models;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Abstractions;
using Repositories;
using Services.Integration;

namespace Services;

/// <summary>Simulated payment (PayPal, COD) through the IPaymentGateway plug-ins. Owner: Member 4.
/// Rules: controllers call this service only; this service calls repositories only (never DbContext).</summary>
public class PaymentService : IPaymentService
{
    private readonly IPaymentRepository _paymentRepository;
    private readonly IOrderRepository _orderRepository;
    private readonly IShippingInfoRepository _shippingInfoRepository;
    private readonly IEnumerable<IPaymentGateway> _gateways;
    private readonly ILogger<PaymentService> _logger;
    private readonly INotificationService? _notificationService;

    public PaymentService(
        IPaymentRepository paymentRepository,
        IOrderRepository orderRepository,
        IShippingInfoRepository shippingInfoRepository,
        IEnumerable<IPaymentGateway> gateways,
        ILogger<PaymentService>? logger = null,
        INotificationService? notificationService = null)
    {
        _paymentRepository = paymentRepository;
        _orderRepository = orderRepository;
        _shippingInfoRepository = shippingInfoRepository;
        _gateways = gateways;
        _logger = logger ?? NullLogger<PaymentService>.Instance;
        _notificationService = notificationService;
    }

    public ServiceResult<Payment> Pay(int orderId, int userId, string method)
    {
        if (orderId <= 0 || userId <= 0)
            return ServiceResult<Payment>.Fail("Invalid order or user.");

        var order = _orderRepository.GetByIdForBuyer(orderId, userId);
        if (order == null)
            return ServiceResult<Payment>.Fail("Order not found.");

        return ProcessPayment(order, userId, method);
    }

    public ServiceResult<Payment> PayForGuest(int orderId, Guid checkoutRequestId, string method)
    {
        if (orderId <= 0 || checkoutRequestId == Guid.Empty)
            return ServiceResult<Payment>.Fail("Invalid guest checkout request.");

        var order = _orderRepository.GetByIdForGuest(orderId, checkoutRequestId);
        if (order == null)
            return ServiceResult<Payment>.Fail("Order not found.");

        return ProcessPayment(order, null, method);
    }

    private ServiceResult<Payment> ProcessPayment(Order order, int? userId, string method)
    {
        if (string.IsNullOrWhiteSpace(method))
            return ServiceResult<Payment>.Fail("Select a payment method.");

        if (!string.Equals(order.Status, "Pending", StringComparison.OrdinalIgnoreCase))
            return ServiceResult<Payment>.Fail($"Order #{order.Id} cannot be paid in status '{order.Status}'.");

        var existingPayment = _paymentRepository.GetByOrderId(order.Id);
        if (existingPayment != null &&
            (string.Equals(existingPayment.Status, "Paid", StringComparison.OrdinalIgnoreCase) ||
             string.Equals(existingPayment.Status, "Pending", StringComparison.OrdinalIgnoreCase)))
        {
            return ServiceResult<Payment>.Fail($"A payment ({existingPayment.Method} - {existingPayment.Status}) already exists for this order.");
        }

        var gateway = _gateways.FirstOrDefault(g =>
            string.Equals(g.Name, method.Trim(), StringComparison.OrdinalIgnoreCase));
        if (gateway == null)
            return ServiceResult<Payment>.Fail("Unsupported payment method.");

        var amount = Math.Max(0m, (order.TotalPrice ?? 0m) - (order.DiscountAmount ?? 0m));
        if (amount <= 0)
            return ServiceResult<Payment>.Fail("Order total must be greater than zero.");

        var chargeResult = gateway.Charge(new PaymentGatewayRequest
        {
            OrderId = order.Id,
            Amount = amount,
            BuyerEmail = order.GuestEmail
        });

        _logger.LogInformation(
            "Payment attempt OrderId={OrderId}, UserId={UserId}, Method={Method}, Success={Success}, TransactionId={TransactionId}",
            order.Id, userId, gateway.Name, chargeResult.Success, chargeResult.TransactionId);

        if (!chargeResult.Success)
        {
            _paymentRepository.Add(new Payment
            {
                OrderId = order.Id,
                UserId = userId,
                Amount = amount,
                Method = gateway.Name,
                Status = "Failed",
                PaidAt = DateTime.UtcNow,
                TransactionId = chargeResult.TransactionId
            });
            if (userId.HasValue)
            {
                _notificationService?.Push(
                    userId.Value,
                    NotificationTypes.Order,
                    $"Payment failed for Order #{order.Id}",
                    $"Your {gateway.Name} payment of ${amount:N2} did not complete. Please retry from My orders.");
            }
            return ServiceResult<Payment>.Fail(chargeResult.ErrorMessage ?? "Payment failed.");
        }

        var isCod = string.Equals(gateway.Name, "COD", StringComparison.OrdinalIgnoreCase);
        var payment = _paymentRepository.Add(new Payment
        {
            OrderId = order.Id,
            UserId = userId,
            Amount = amount,
            Method = gateway.Name,
            Status = isCod ? "Pending" : "Paid",
            PaidAt = DateTime.UtcNow,
            TransactionId = chargeResult.TransactionId
        });

        _orderRepository.UpdateStatus(order.Id, isCod ? "Confirmed" : "Paid");

        if (_shippingInfoRepository.GetByOrderId(order.Id) == null)
        {
            _shippingInfoRepository.Add(new ShippingInfo
            {
                OrderId = order.Id,
                Carrier = "Standard Shipping",
                TrackingNumber = $"TRK-{order.Id}-{DateTime.UtcNow:yyyyMMdd}",
                Status = "Preparing",
                EstimatedArrival = DateTime.UtcNow.AddDays(5)
            });
        }

        if (userId.HasValue)
        {
            _notificationService?.PushOnce(
                userId.Value,
                NotificationTypes.Order,
                isCod ? $"Order #{order.Id} confirmed (COD)" : $"Payment received for Order #{order.Id}",
                isCod
                    ? $"Order #{order.Id} (${amount:N2}) is confirmed for Cash on Delivery. Reference: {payment.TransactionId}."
                    : $"Your {gateway.Name} payment of ${amount:N2} succeeded. Transaction ID: {payment.TransactionId}.");
        }

        return ServiceResult<Payment>.Ok(payment,
            isCod ? "Order confirmed with Cash on Delivery." : "Payment completed successfully.");
    }

    public List<Payment> GetByUser(int userId)
        => userId <= 0 ? new List<Payment>() : _paymentRepository.GetByUserId(userId);

    public Payment? GetByOrder(int orderId, int userId)
    {
        if (orderId <= 0 || userId <= 0) return null;
        var order = _orderRepository.GetByIdForBuyer(orderId, userId);
        return order == null ? null : _paymentRepository.GetByOrderId(orderId);
    }
}
