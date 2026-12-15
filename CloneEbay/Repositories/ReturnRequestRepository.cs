using BusinessObjects.Models;
using DataAccessLayer;

namespace Repositories;

public class ReturnRequestRepository : IReturnRequestRepository
{
    public List<ReturnRequest> GetAll() => ReturnRequestDAO.Instance.GetAll();
    public ReturnRequest? GetById(int id) => ReturnRequestDAO.Instance.GetById(id);
    public ReturnRequest Add(ReturnRequest entity) => ReturnRequestDAO.Instance.Add(entity);
    public bool Update(ReturnRequest entity) => ReturnRequestDAO.Instance.Update(entity);
    public bool Delete(int id) => ReturnRequestDAO.Instance.Delete(id);
}
