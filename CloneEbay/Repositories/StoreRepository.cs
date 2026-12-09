using BusinessObjects.Models;
using DataAccessLayer;

namespace Repositories;

public class StoreRepository : IStoreRepository
{
    public List<Store> GetAll() => StoreDAO.Instance.GetAll();
    public Store? GetById(int id) => StoreDAO.Instance.GetById(id);
    public Store Add(Store entity) => StoreDAO.Instance.Add(entity);
    public bool Update(Store entity) => StoreDAO.Instance.Update(entity);
    public bool Delete(int id) => StoreDAO.Instance.Delete(id);
}
