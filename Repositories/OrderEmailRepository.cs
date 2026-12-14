using BusinessObjects.Models;
using DataAccessLayer;

namespace Repositories;

public sealed class OrderEmailRepository : IOrderEmailRepository
{
    public List<int> GetQueuedIds(int limit) => OrderEmailDAO.Instance.GetQueuedIds(limit);
    public OrderEmailOutbox? TryClaim(int orderId) => OrderEmailDAO.Instance.TryClaim(orderId);
    public void Complete(int orderId, bool sent, string? reason) => OrderEmailDAO.Instance.Complete(orderId, sent, reason);
}
