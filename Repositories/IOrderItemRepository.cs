using BusinessObjects.DTOs;
using BusinessObjects.Models;

namespace Repositories;

public interface IOrderItemRepository : IBaseRepository<OrderItem>
{
    List<OrderItem> GetByOrderId(int orderId);
    List<OrderItemDetailDto> GetDetailsByOrderId(int orderId);
}
