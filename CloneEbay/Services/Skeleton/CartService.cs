using BusinessObjects.DTOs;
using BusinessObjects.Models;
using Repositories;

namespace Services;

/// <summary>Server side cart. The browser keeps a local cart (localStorage) that is merged after login. Owner: Member 3.
/// Rules: controllers call this service only; this service calls repositories only (never DbContext).</summary>
public class CartService : ICartService
{
    private readonly ICartItemRepository _cartItemRepository;

    public CartService(ICartItemRepository cartItemRepository)
    {
        _cartItemRepository = cartItemRepository;
    }

    public List<CartItem> GetServerCart(int userId)
        => throw new NotImplementedException("TODO (Member 3): implement GetServerCart");

    public ServiceResult AddItem(int userId, int productId, int quantity)
        => throw new NotImplementedException("TODO (Member 3): implement AddItem");

    public ServiceResult UpdateQuantity(int userId, int productId, int quantity)
        => throw new NotImplementedException("TODO (Member 3): implement UpdateQuantity");

    public ServiceResult RemoveItem(int userId, int productId)
        => throw new NotImplementedException("TODO (Member 3): implement RemoveItem");

    public ServiceResult MergeLocalCart(int userId, List<CartItem> localItems)
        => throw new NotImplementedException("TODO (Member 3): implement MergeLocalCart");
}
