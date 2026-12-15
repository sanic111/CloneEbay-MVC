using BusinessObjects.Models;

namespace Repositories;

public interface IPaymentRepository : IBaseRepository<Payment>
{
    Payment? GetByOrderId(int orderId);
    List<Payment> GetByUserId(int userId);
}
