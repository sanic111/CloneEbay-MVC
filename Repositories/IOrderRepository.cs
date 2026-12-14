using BusinessObjects.Models;
using BusinessObjects.DTOs;

namespace Repositories;

public interface IOrderRepository : IBaseRepository<Order>
{
    CartLine? QuoteSpecial(int buyerId, int productId, string purchaseType, int? offerId);
    (Order? Order, string Error) CreatePending(int? buyerId, PlaceOrderRequest request, bool useCurrentCart = false);
}
