using BusinessObjects.Models;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer;

/// <summary>Singleton DAO for Payment. Owner: Member 4.</summary>
public sealed class PaymentDAO : BaseDAO<Payment>
{
    private static readonly Lazy<PaymentDAO> _instance = new(() => new PaymentDAO());

    private PaymentDAO() { }

    public static PaymentDAO Instance => _instance.Value;

    public Payment? GetByOrderId(int orderId)
    {
        using var db = NewContext();
        return db.Payments.AsNoTracking()
            .Where(p => p.OrderId == orderId)
            .OrderByDescending(p => p.PaidAt)
            .ThenByDescending(p => p.Id)
            .FirstOrDefault();
    }

    public List<Payment> GetByUserId(int userId)
    {
        using var db = NewContext();
        return db.Payments.AsNoTracking()
            .Where(p => p.UserId == userId)
            .OrderByDescending(p => p.PaidAt)
            .ThenByDescending(p => p.Id)
            .ToList();
    }
}
