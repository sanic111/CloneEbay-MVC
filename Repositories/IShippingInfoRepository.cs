using BusinessObjects.Models;

namespace Repositories;

public interface IShippingInfoRepository : IBaseRepository<ShippingInfo>
{
    ShippingInfo? GetByOrderId(int orderId);
}
