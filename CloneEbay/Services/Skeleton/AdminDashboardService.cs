using BusinessObjects.DTOs;
using BusinessObjects.Models;
using Repositories;

namespace Services;

/// <summary>Overview numbers for the admin dashboard. Owner: Group 3 (Admin).
/// Rules: controllers call this service only; this service calls repositories only (never DbContext).</summary>
public class AdminDashboardService : IAdminDashboardService
{
    private readonly IUserRepository _userRepository;
    private readonly IProductRepository _productRepository;
    private readonly IOrderRepository _orderRepository;

    public AdminDashboardService(IUserRepository userRepository, IProductRepository productRepository, IOrderRepository orderRepository)
    {
        _userRepository = userRepository;
        _productRepository = productRepository;
        _orderRepository = orderRepository;
    }

    public int CountUsers()
        => throw new NotImplementedException("TODO (Group 3 (Admin)): implement CountUsers");

    public int CountProducts()
        => throw new NotImplementedException("TODO (Group 3 (Admin)): implement CountProducts");

    public int CountOrders()
        => throw new NotImplementedException("TODO (Group 3 (Admin)): implement CountOrders");
}
