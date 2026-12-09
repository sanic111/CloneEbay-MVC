using BusinessObjects.DTOs;
using BusinessObjects.Models;

namespace Services;

/// <summary>Confirm orders, print shipping label (simulated), update delivery status. Owner: Group 2 (Seller).</summary>
public interface ISellerOrderService
{
    List<Order> GetSellerOrders(int sellerId);
    ServiceResult Confirm(int sellerId, int orderId);
    ServiceResult UpdateDeliveryStatus(int sellerId, int orderId, string status);
}
