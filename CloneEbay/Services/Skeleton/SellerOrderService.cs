using BusinessObjects.DTOs;
using BusinessObjects.Models;
using Repositories;

namespace Services;

/// <summary>Confirm orders, print shipping label (simulated), update delivery status. Owner: Group 2 (Seller).
/// Rules: controllers call this service only; this service calls repositories only (never DbContext).</summary>
public class SellerOrderService : ISellerOrderService
{
    private readonly IOrderRepository _orderRepository;
    private readonly IShippingInfoRepository _shippingInfoRepository;

    public SellerOrderService(IOrderRepository orderRepository, IShippingInfoRepository shippingInfoRepository)
    {
        _orderRepository = orderRepository;
        _shippingInfoRepository = shippingInfoRepository;
    }

    public List<Order> GetSellerOrders(int sellerId)
        => throw new NotImplementedException("TODO (Group 2 (Seller)): implement GetSellerOrders");

    public ServiceResult Confirm(int sellerId, int orderId)
        => throw new NotImplementedException("TODO (Group 2 (Seller)): implement Confirm");

    public ServiceResult UpdateDeliveryStatus(int sellerId, int orderId, string status)
        => throw new NotImplementedException("TODO (Group 2 (Seller)): implement UpdateDeliveryStatus");
}
