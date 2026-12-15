using BusinessObjects.DTOs;
using BusinessObjects.Models;

namespace Services;

/// <summary>Sales report per week / month. Owner: Group 2 (Seller).</summary>
public interface ISellerReportService
{
    decimal GetRevenue(int sellerId, DateTime from, DateTime to);
    int CountOrders(int sellerId, DateTime from, DateTime to);
}
