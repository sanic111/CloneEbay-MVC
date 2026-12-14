using BusinessObjects.Models;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer;

public sealed class OrderEmailDAO : BaseDAO<OrderEmailOutbox>
{
    private static readonly Lazy<OrderEmailDAO> _instance = new(() => new OrderEmailDAO());
    private OrderEmailDAO() { }
    public static OrderEmailDAO Instance => _instance.Value;

    public List<int> GetQueuedIds(int limit)
    {
        using var db = NewContext();
        return db.OrderEmails.AsNoTracking().Where(x => x.Status == "Queued")
            .OrderBy(x => x.OrderId).Select(x => x.OrderId).Take(Math.Clamp(limit, 1, 20)).ToList();
    }

    public OrderEmailOutbox? TryClaim(int orderId)
    {
        using var db = NewContext();
        var now = DateTime.UtcNow;
        // Single conditional SQL update: only one worker can take the queued row.
        // An ambiguous database failure may leave Sending; never automatically resend it.
        var changed = db.OrderEmails.Where(x => x.OrderId == orderId && x.Status == "Queued")
            .ExecuteUpdate(s => s.SetProperty(x => x.Status, "Sending")
                .SetProperty(x => x.ClaimedAt, (DateTime?)now));
        return changed == 1 ? db.OrderEmails.AsNoTracking().SingleOrDefault(x => x.OrderId == orderId) : null;
    }

    public void Complete(int orderId, bool sent, string? reason)
    {
        using var db = NewContext();
        var now = DateTime.UtcNow;
        db.OrderEmails.Where(x => x.OrderId == orderId && x.Status == "Sending")
            .ExecuteUpdate(s => s.SetProperty(x => x.Status, sent ? "Sent" : "Failed")
                .SetProperty(x => x.CompletedAt, (DateTime?)now)
                .SetProperty(x => x.FailureReason, reason));
    }
}
