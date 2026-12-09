using BusinessObjects.Models;
using DataAccessLayer;

namespace Repositories;

public class DisputeRepository : IDisputeRepository
{
    public List<Dispute> GetAll() => DisputeDAO.Instance.GetAll();
    public Dispute? GetById(int id) => DisputeDAO.Instance.GetById(id);
    public Dispute Add(Dispute entity) => DisputeDAO.Instance.Add(entity);
    public bool Update(Dispute entity) => DisputeDAO.Instance.Update(entity);
    public bool Delete(int id) => DisputeDAO.Instance.Delete(id);
}
