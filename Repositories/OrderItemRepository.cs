using BusinessObjects.DTOs;
using BusinessObjects.Models;
using DataAccessLayer;

namespace Repositories;

public class OrderItemRepository : IOrderItemRepository
{
    public List<OrderItem> GetByOrderId(int orderId) => OrderItemDAO.Instance.GetByOrderId(orderId);
    public List<OrderItemDetailDto> GetDetailsByOrderId(int orderId) => OrderItemDAO.Instance.GetDetailsByOrderId(orderId);
    public List<OrderItem> GetAll() => OrderItemDAO.Instance.GetAll();
    public OrderItem? GetById(int id) => OrderItemDAO.Instance.GetById(id);
    public OrderItem Add(OrderItem entity) => OrderItemDAO.Instance.Add(entity);
    public bool Update(OrderItem entity) => OrderItemDAO.Instance.Update(entity);
    public bool Delete(int id) => OrderItemDAO.Instance.Delete(id);
}
