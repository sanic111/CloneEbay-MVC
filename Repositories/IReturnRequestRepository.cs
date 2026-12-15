using BusinessObjects.Models;

namespace Repositories;

public interface IReturnRequestRepository : IBaseRepository<ReturnRequest>
{
    List<ReturnRequest> GetByUser(int userId);
    ReturnRequest? GetByOrderId(int orderId, int userId);
    bool ExistsForOrder(int orderId, int userId);
}
