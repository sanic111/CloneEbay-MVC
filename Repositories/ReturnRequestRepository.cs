using BusinessObjects.Models;
using DataAccessLayer;

namespace Repositories;

public class ReturnRequestRepository : IReturnRequestRepository
{
    public List<ReturnRequest> GetByUser(int userId) => ReturnRequestDAO.Instance.GetByUser(userId);
    public ReturnRequest? GetByOrderId(int orderId, int userId) => ReturnRequestDAO.Instance.GetByOrderId(orderId, userId);
    public bool ExistsForOrder(int orderId, int userId) => ReturnRequestDAO.Instance.ExistsForOrder(orderId, userId);
    public List<ReturnRequest> GetAll() => ReturnRequestDAO.Instance.GetAll();
    public ReturnRequest? GetById(int id) => ReturnRequestDAO.Instance.GetById(id);
    public ReturnRequest Add(ReturnRequest entity) => ReturnRequestDAO.Instance.Add(entity);
    public bool Update(ReturnRequest entity) => ReturnRequestDAO.Instance.Update(entity);
    public bool Delete(int id) => ReturnRequestDAO.Instance.Delete(id);
}
