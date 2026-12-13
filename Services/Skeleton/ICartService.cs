using BusinessObjects.DTOs;
using BusinessObjects.Models;

namespace Services;

/// <summary>Server side cart. The browser keeps a local cart (localStorage) that is merged after login. Owner: Member 3.</summary>
public interface ICartService
{
    List<CartItem> GetServerCart(int userId);
    List<CartLine> Quote(List<CartInput> items);
    ServiceResult AddItem(int userId, int productId, int quantity);
    ServiceResult UpdateQuantity(int userId, int productId, int quantity);
    ServiceResult RemoveItem(int userId, int productId);
    ServiceResult MergeLocalCart(int userId, List<CartItem> localItems);
}
