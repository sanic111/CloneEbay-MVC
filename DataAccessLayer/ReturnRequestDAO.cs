using BusinessObjects.Models;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer;

/// <summary>Singleton DAO for ReturnRequest. Owner: Member 4.</summary>
public sealed class ReturnRequestDAO : BaseDAO<ReturnRequest>
{
    private static readonly Lazy<ReturnRequestDAO> _instance = new(() => new ReturnRequestDAO());

    private ReturnRequestDAO() { }

    public static ReturnRequestDAO Instance => _instance.Value;

    public List<ReturnRequest> GetByUser(int userId)
    {
        using var db = NewContext();
        return db.ReturnRequests.AsNoTracking()
            .Where(r => r.UserId == userId)
            .OrderByDescending(r => r.CreatedAt)
            .ThenByDescending(r => r.Id)
            .ToList();
    }

    public ReturnRequest? GetByOrderId(int orderId, int userId)
    {
        using var db = NewContext();
        return db.ReturnRequests.AsNoTracking()
            .FirstOrDefault(r => r.OrderId == orderId && r.UserId == userId);
    }

    public bool ExistsForOrder(int orderId, int userId)
    {
        using var db = NewContext();
        return db.ReturnRequests.AsNoTracking()
            .Any(r => r.OrderId == orderId && r.UserId == userId);
    }
}
