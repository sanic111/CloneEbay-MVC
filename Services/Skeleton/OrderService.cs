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

    public OrderService(IOrderRepository orderRepository, IOrderItemRepository orderItemRepository, IAddressService addresses)
    {
        _orderRepository = orderRepository;
        _orderItemRepository = orderItemRepository;
        _addresses = addresses;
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
        return Result(_orderRepository.CreatePending(buyerId, request));
    }

    private static ServiceResult<Order> Result((Order? Order, string Error) result) => result.Order == null
        ? ServiceResult<Order>.Fail(result.Error) : ServiceResult<Order>.Ok(result.Order, "Order created. Payment is pending.");

    public List<Order> GetOrderHistory(int buyerId)
        => throw new NotImplementedException("TODO (Member 3 / 4): implement GetOrderHistory");

    public Order? GetOrderDetail(int buyerId, int orderId)
        => throw new NotImplementedException("TODO (Member 3 / 4): implement GetOrderDetail");
}
