using BusinessObjects.Models;
using DataAccessLayer;

namespace Repositories;

public class BidRepository : IBidRepository
{
    public List<Bid> GetAll() => BidDAO.Instance.GetAll();
    public Bid? GetById(int id) => BidDAO.Instance.GetById(id);
    public Bid Add(Bid entity) => BidDAO.Instance.Add(entity);
    public bool Update(Bid entity) => BidDAO.Instance.Update(entity);
    public bool Delete(int id) => BidDAO.Instance.Delete(id);
}
