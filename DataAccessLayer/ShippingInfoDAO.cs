using BusinessObjects.Models;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer;

/// <summary>Singleton DAO for ShippingInfo. Owner: Member 4.</summary>
public sealed class ShippingInfoDAO : BaseDAO<ShippingInfo>
{
    private static readonly Lazy<ShippingInfoDAO> _instance = new(() => new ShippingInfoDAO());

    private ShippingInfoDAO() { }

    public static ShippingInfoDAO Instance => _instance.Value;

    public ShippingInfo? GetByOrderId(int orderId)
    {
        using var db = NewContext();
        return db.ShippingInfos.AsNoTracking()
            .Where(s => s.OrderId == orderId)
            .OrderByDescending(s => s.Id)
            .FirstOrDefault();
    }
}
