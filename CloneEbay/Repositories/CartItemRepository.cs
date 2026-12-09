using BusinessObjects.Models;
using DataAccessLayer;

namespace Repositories;

public class CartItemRepository : ICartItemRepository
{
    public List<CartItem> GetAll() => CartItemDAO.Instance.GetAll();
    public CartItem? GetById(int id) => CartItemDAO.Instance.GetById(id);
    public CartItem Add(CartItem entity) => CartItemDAO.Instance.Add(entity);
    public bool Update(CartItem entity) => CartItemDAO.Instance.Update(entity);
    public bool Delete(int id) => CartItemDAO.Instance.Delete(id);
}
