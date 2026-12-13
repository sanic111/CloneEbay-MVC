using BusinessObjects.Models;
using BusinessObjects.DTOs;

namespace Repositories;

public interface IOrderRepository : IBaseRepository<Order>
{
    (Order? Order, string Error) CreatePending(int? buyerId, PlaceOrderRequest request, bool useCurrentCart = false);
}
