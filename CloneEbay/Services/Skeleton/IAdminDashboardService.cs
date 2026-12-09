using BusinessObjects.DTOs;
using BusinessObjects.Models;

namespace Services;

/// <summary>Overview numbers for the admin dashboard. Owner: Group 3 (Admin).</summary>
public interface IAdminDashboardService
{
    int CountUsers();
    int CountProducts();
    int CountOrders();
}
