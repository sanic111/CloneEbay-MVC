using BusinessObjects.Models;

namespace Repositories;

public interface ICartItemRepository : IBaseRepository<CartItem>
{
    List<CartItem> GetByUser(int userId);
    bool ChangeQuantity(int userId, int productId, int quantity, int stock, bool increment);
    void RemoveForUser(int userId, int productId);
    void Merge(int userId, List<CartItem> items);
}
