using BusinessObjects.Models;
using DataAccessLayer;

namespace Repositories;

public class CartItemRepository : ICartItemRepository
{
    public List<CartItem> GetByUser(int userId) => CartItemDAO.Instance.GetByUser(userId);
    public bool ChangeQuantity(int userId, int productId, int quantity, int stock, bool increment)
        => CartItemDAO.Instance.ChangeQuantity(userId, productId, quantity, stock, increment);
    public void RemoveForUser(int userId, int productId) => CartItemDAO.Instance.RemoveForUser(userId, productId);
    public void Merge(int userId, List<CartItem> items) => CartItemDAO.Instance.Merge(userId, items);
    public List<CartItem> GetAll() => CartItemDAO.Instance.GetAll();
    public CartItem? GetById(int id) => CartItemDAO.Instance.GetById(id);
    public CartItem Add(CartItem entity) => CartItemDAO.Instance.Add(entity);
    public bool Update(CartItem entity) => CartItemDAO.Instance.Update(entity);
    public bool Delete(int id) => CartItemDAO.Instance.Delete(id);
}
