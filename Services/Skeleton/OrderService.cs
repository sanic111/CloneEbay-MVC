using BusinessObjects.Helpers;
using BusinessObjects.DTOs;
using BusinessObjects.Models;
using Repositories;

namespace Services;

/// <summary>Create orders (checkout) and read the order history. Owner: Member 3 / 4.
/// Rules: controllers call this service only; this service calls repositories only (never DbContext).</summary>
public class OrderService : IOrderService
{
    private readonly IOrderRepository _orderRepository;
    private readonly IOrderItemRepository _orderItemRepository;
    private readonly IAddressService _addresses;
    private readonly IAddressRepository? _addressRepository;
    private readonly IPaymentRepository? _paymentRepository;
    private readonly IShippingInfoRepository? _shippingInfoRepository;
    private readonly IReturnRequestRepository? _returnRequestRepository;
    private readonly INotificationService? _notificationService;

    public OrderService(
        IOrderRepository orderRepository,
        IOrderItemRepository orderItemRepository,
        IAddressService addresses,
        IAddressRepository? addressRepository = null,
        IPaymentRepository? paymentRepository = null,
        IShippingInfoRepository? shippingInfoRepository = null,
        IReturnRequestRepository? returnRequestRepository = null,
        INotificationService? notificationService = null)
    {
        _orderRepository = orderRepository;
        _orderItemRepository = orderItemRepository;
        _addresses = addresses;
        _addressRepository = addressRepository;
        _paymentRepository = paymentRepository;
        _shippingInfoRepository = shippingInfoRepository;
        _returnRequestRepository = returnRequestRepository;
        _notificationService = notificationService;
    }

    public CartLine? QuoteSpecial(int buyerId, int productId, string purchaseType, int? offerId)
        => buyerId > 0 && productId > 0 && PurchaseRules.IsSpecial(purchaseType) && PurchaseRules.ValidSource(purchaseType, offerId)
            ? _orderRepository.QuoteSpecial(buyerId, productId, purchaseType, offerId) : null;

    // Existing interface remains callable by Member 4. This overload buys the current server cart.
    public ServiceResult<Order> PlaceOrder(int buyerId, int addressId, string? couponCode)
    {
        if (buyerId <= 0 || addressId <= 0) return ServiceResult<Order>.Fail("Invalid buyer or address.");
        if (!string.IsNullOrWhiteSpace(couponCode)) return ServiceResult<Order>.Fail("Coupon integration is not available yet.");
        return Result(_orderRepository.CreatePending(buyerId, new PlaceOrderRequest { RequestId = Guid.NewGuid(), AddressId = addressId }, true));
    }

    public ServiceResult<Order> PlaceOrder(int? buyerId, PlaceOrderRequest request)
    {
        if (request.RequestId == Guid.Empty || request.Items == null || request.Items.Count == 0 || request.Items.Count > 100
            || request.Items.Any(i => i == null || i.ProductId <= 0 || i.Quantity <= 0 || i.UnitPrice <= 0))
            return ServiceResult<Order>.Fail("Review valid checkout items before placing an order.");
        if (!PurchaseRules.ValidSource(request.PurchaseType, request.OfferId) ||
            (PurchaseRules.IsSpecial(request.PurchaseType) && (!buyerId.HasValue || !request.Direct || request.Items.Count != 1 || request.Items[0].Quantity != 1)))
            return ServiceResult<Order>.Fail("Invalid purchase source. Sign in and review the item again.");
        if (buyerId.HasValue)
        {
            if (buyerId.Value <= 0 || request.AddressId.GetValueOrDefault() <= 0) return ServiceResult<Order>.Fail("Choose a shipping address.");
        }
        else
        {
            if (request.GuestAddress == null || string.IsNullOrWhiteSpace(request.GuestAddress.PostalCode))
                return ServiceResult<Order>.Fail("Enter your shipping address and ZIP code.");
            request.GuestEmail = request.GuestEmail?.Trim();
            var validation = _addresses.ValidateGuest(request.GuestEmail, request.GuestAddress);
            if (!validation.Success) return ServiceResult<Order>.Fail(validation.Message);
            var a = request.GuestAddress;
            a.FullName = a.FullName!.Trim(); a.Street = a.Street!.Trim(); a.City = a.City!.Trim();
            a.Country = a.Country!.Trim(); a.Phone = a.Phone!.Trim(); a.State = a.State?.Trim();
            a.Street2 = a.Street2?.Trim(); a.PostalCode = a.PostalCode?.Trim();
        }
        request.CouponCode = string.IsNullOrWhiteSpace(request.CouponCode) ? null : CouponRules.Normalize(request.CouponCode);
        var created = Result(_orderRepository.CreatePending(buyerId, request));
        if (created.Success && created.Data != null && buyerId.HasValue)
        {
            var net = Math.Max(0m, (created.Data.TotalPrice ?? 0m) - (created.Data.DiscountAmount ?? 0m));
            var couponInfo = !string.IsNullOrWhiteSpace(created.Data.CouponCode) && (created.Data.DiscountAmount ?? 0m) > 0
                ? $" (coupon {created.Data.CouponCode} saved ${created.Data.DiscountAmount:N2})"
                : "";
            _notificationService?.PushOnce(
                buyerId.Value,
                NotificationTypes.Order,
                $"Order #{created.Data.Id} placed",
                $"Your order #{created.Data.Id} totaling ${net:N2}{couponInfo} has been created and is awaiting payment.");
        }
        return created;
    }

    private static ServiceResult<Order> Result((Order? Order, string Error) result) => result.Order == null
        ? ServiceResult<Order>.Fail(result.Error) : ServiceResult<Order>.Ok(result.Order, "Order created. Payment is pending.");

    public List<Order> GetOrderHistory(int buyerId)
        => buyerId <= 0 ? new List<Order>() : _orderRepository.GetByBuyer(buyerId);

    public Order? GetOrderDetail(int buyerId, int orderId)
        => buyerId <= 0 || orderId <= 0 ? null : _orderRepository.GetByIdForBuyer(orderId, buyerId);

    public OrderDetailDto? GetOrderFullDetail(int buyerId, int orderId)
    {
        var order = GetOrderDetail(buyerId, orderId);
        if (order == null) return null;

        return new OrderDetailDto
        {
            Order = order,
            Items = _orderItemRepository.GetDetailsByOrderId(order.Id),
            ShippingAddress = order.AddressId.HasValue ? _addressRepository?.GetById(order.AddressId.Value) : null,
            Payment = _paymentRepository?.GetByOrderId(order.Id),
            ShippingInfo = _shippingInfoRepository?.GetByOrderId(order.Id),
            ReturnRequest = _returnRequestRepository?.GetByOrderId(order.Id, buyerId)
        };
    }

    public ServiceResult CancelPendingOrder(int buyerId, int orderId)
    {
        if (buyerId <= 0 || orderId <= 0)
            return ServiceResult.Fail("Invalid order or user.");

        var (success, error) = _orderRepository.CancelPending(orderId, buyerId);
        if (success)
        {
            _notificationService?.PushOnce(
                buyerId,
                NotificationTypes.Order,
                $"Order #{orderId} cancelled",
                $"Order #{orderId} has been cancelled and reserved stock has been restored.");
            return ServiceResult.Ok($"Order #{orderId} has been cancelled and reserved stock restored.");
        }
        return ServiceResult.Fail(error);
    }

    public ServiceResult ConfirmDelivery(int buyerId, int orderId)
    {
        if (buyerId <= 0 || orderId <= 0)
            return ServiceResult.Fail("Invalid order or user.");

        var (success, error) = _orderRepository.MarkDelivered(orderId, buyerId);
        if (!success)
            return ServiceResult.Fail(error);

        _notificationService?.PushOnce(
            buyerId,
            NotificationTypes.Order,
            $"Order #{orderId} delivered",
            $"Order #{orderId} is now marked as Delivered. You can write a product review or request a return if needed.");

        return ServiceResult.Ok($"Order #{orderId} marked as delivered. You can now review the purchased items.");
    }
}
