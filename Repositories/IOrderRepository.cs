using BusinessObjects.Models;
using BusinessObjects.DTOs;

namespace Repositories;

public interface IOrderRepository : IBaseRepository<Order>
{
    CartLine? QuoteSpecial(int buyerId, int productId, string purchaseType, int? offerId);
    (Order? Order, string Error) CreatePending(int? buyerId, PlaceOrderRequest request, bool useCurrentCart = false);
    List<Order> GetByBuyer(int buyerId);
    Order? GetByIdForBuyer(int orderId, int buyerId);
    Order? GetByIdForGuest(int orderId, Guid checkoutRequestId);
    bool UpdateStatus(int orderId, string status);
    (bool Success, string Error) CancelPending(int orderId, int buyerId);
    (bool Success, string Error) MarkDelivered(int orderId, int buyerId);
}
