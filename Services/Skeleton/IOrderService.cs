using BusinessObjects.DTOs;
using BusinessObjects.Models;

namespace Services;

/// <summary>Create orders (checkout) and read the order history. Owner: Member 3 / 4.</summary>
public interface IOrderService
{
    CartLine? QuoteSpecial(int buyerId, int productId, string purchaseType, int? offerId);
    ServiceResult<Order> PlaceOrder(int buyerId, int addressId, string? couponCode);
    ServiceResult<Order> PlaceOrder(int? buyerId, PlaceOrderRequest request);
    List<Order> GetOrderHistory(int buyerId);
    Order? GetOrderDetail(int buyerId, int orderId);
    OrderDetailDto? GetOrderFullDetail(int buyerId, int orderId);
    ServiceResult CancelPendingOrder(int buyerId, int orderId);
    ServiceResult ConfirmDelivery(int buyerId, int orderId);
}
