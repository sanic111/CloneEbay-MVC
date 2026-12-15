using BusinessObjects.Models;
using DataAccessLayer;

namespace Repositories;

public class ShippingInfoRepository : IShippingInfoRepository
{
    public ShippingInfo? GetByOrderId(int orderId) => ShippingInfoDAO.Instance.GetByOrderId(orderId);
    public List<ShippingInfo> GetAll() => ShippingInfoDAO.Instance.GetAll();
    public ShippingInfo? GetById(int id) => ShippingInfoDAO.Instance.GetById(id);
    public ShippingInfo Add(ShippingInfo entity) => ShippingInfoDAO.Instance.Add(entity);
    public bool Update(ShippingInfo entity) => ShippingInfoDAO.Instance.Update(entity);
    public bool Delete(int id) => ShippingInfoDAO.Instance.Delete(id);
}
