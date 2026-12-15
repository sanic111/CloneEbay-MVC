using BusinessObjects.Models;

namespace Repositories;

public interface IOrderEmailRepository
{
    List<int> GetQueuedIds(int limit);
    OrderEmailOutbox? TryClaim(int orderId);
    void Complete(int orderId, bool sent, string? reason);
}
