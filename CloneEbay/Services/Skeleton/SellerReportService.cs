using BusinessObjects.DTOs;
using BusinessObjects.Models;
using Repositories;

namespace Services;

/// <summary>Sales report per week / month. Owner: Group 2 (Seller).
/// Rules: controllers call this service only; this service calls repositories only (never DbContext).</summary>
public class SellerReportService : ISellerReportService
{
    private readonly IOrderRepository _orderRepository;

    public SellerReportService(IOrderRepository orderRepository)
    {
        _orderRepository = orderRepository;
    }

    public decimal GetRevenue(int sellerId, DateTime from, DateTime to)
        => throw new NotImplementedException("TODO (Group 2 (Seller)): implement GetRevenue");

    public int CountOrders(int sellerId, DateTime from, DateTime to)
        => throw new NotImplementedException("TODO (Group 2 (Seller)): implement CountOrders");
}
