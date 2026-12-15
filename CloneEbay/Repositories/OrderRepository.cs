using BusinessObjects.Models;
using DataAccessLayer;

namespace Repositories;

public class OrderRepository : IOrderRepository
{
    public List<Order> GetAll() => OrderDAO.Instance.GetAll();
    public Order? GetById(int id) => OrderDAO.Instance.GetById(id);
    public Order Add(Order entity) => OrderDAO.Instance.Add(entity);
    public bool Update(Order entity) => OrderDAO.Instance.Update(entity);
    public bool Delete(int id) => OrderDAO.Instance.Delete(id);
}
