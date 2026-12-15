using BusinessObjects.Models;
using DataAccessLayer;

namespace Repositories;

public class InventoryRepository : IInventoryRepository
{
    public List<Inventory> GetAll() => InventoryDAO.Instance.GetAll();
    public Inventory? GetById(int id) => InventoryDAO.Instance.GetById(id);
    public Inventory Add(Inventory entity) => InventoryDAO.Instance.Add(entity);
    public bool Update(Inventory entity) => InventoryDAO.Instance.Update(entity);
    public bool Delete(int id) => InventoryDAO.Instance.Delete(id);
}
