using BusinessObjects.DTOs;
using BusinessObjects.Models;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer;

/// <summary>Singleton DAO for OrderItem. Owner: Member 3 / 4.</summary>
public sealed class OrderItemDAO : BaseDAO<OrderItem>
{
    private static readonly Lazy<OrderItemDAO> _instance = new(() => new OrderItemDAO());

    private OrderItemDAO() { }

    public static OrderItemDAO Instance => _instance.Value;

    public List<OrderItem> GetByOrderId(int orderId)
    {
        using var db = NewContext();
        return db.OrderItems.AsNoTracking()
            .Where(i => i.OrderId == orderId)
            .OrderBy(i => i.Id)
            .ToList();
    }

    public List<OrderItemDetailDto> GetDetailsByOrderId(int orderId)
    {
        using var db = NewContext();
        return (from i in db.OrderItems.AsNoTracking()
                join p in db.Products.AsNoTracking() on i.ProductId equals p.Id into pg
                from p in pg.DefaultIfEmpty()
                where i.OrderId == orderId
                orderby i.Id
                select new OrderItemDetailDto
                {
                    ProductId = i.ProductId ?? 0,
                    ProductTitle = p != null && p.Title != null ? p.Title : $"Product #{i.ProductId}",
                    ProductImage = p != null ? p.Images : null,
                    Quantity = i.Quantity ?? 0,
                    UnitPrice = i.UnitPrice ?? 0m
                }).ToList();
    }
}
