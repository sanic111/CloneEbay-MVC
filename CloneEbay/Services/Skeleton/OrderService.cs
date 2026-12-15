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

    public OrderService(IOrderRepository orderRepository, IOrderItemRepository orderItemRepository)
    {
        _orderRepository = orderRepository;
        _orderItemRepository = orderItemRepository;
    }

    public ServiceResult<Order> PlaceOrder(int buyerId, int addressId, string? couponCode)
        => throw new NotImplementedException("TODO (Member 3 / 4): implement PlaceOrder");

    public List<Order> GetOrderHistory(int buyerId)
        => throw new NotImplementedException("TODO (Member 3 / 4): implement GetOrderHistory");

    public Order? GetOrderDetail(int buyerId, int orderId)
        => throw new NotImplementedException("TODO (Member 3 / 4): implement GetOrderDetail");
}
