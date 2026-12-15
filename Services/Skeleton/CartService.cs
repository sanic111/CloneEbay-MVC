using BusinessObjects.DTOs;
using BusinessObjects.Models;
using BusinessObjects.Helpers;
using Repositories;

namespace Services;

public class CartService : ICartService
{
    private readonly ICartItemRepository _cart;
    private readonly IProductRepository _products;
    public CartService(ICartItemRepository cartItemRepository, IProductRepository products)
    { _cart = cartItemRepository; _products = products; }

    public List<CartItem> GetServerCart(int userId) => _cart.GetByUser(userId);

    public List<CartLine> Quote(List<CartInput> items) => items.Select(x =>
    {
        var p = _products.GetDetail(x.ProductId);
        var available = p != null && !p.IsAuction && x.Quantity > 0 && x.Quantity <= p.Stock;
        return new CartLine
        {
            ProductId = x.ProductId,
            Quantity = x.Quantity,
            Title = p?.Title ?? "Unavailable item",
            ImageUrl = p?.Images.FirstOrDefault() ?? ImageHelper.Placeholder,
            SellerId = p?.SellerId,
            SellerName = p?.StoreName ?? p?.SellerName ?? "Seller",
            UnitPrice = p?.Price ?? 0,
            Stock = p?.Stock ?? 0,
            Available = available,
            Message = available ? "" : p == null || p.IsAuction ? "This item is unavailable for fixed-price purchase." : "Requested quantity is not available."
        };
    }).ToList();

    public ServiceResult AddItem(int userId, int productId, int quantity) => Change(userId, productId, quantity, true);
    public ServiceResult UpdateQuantity(int userId, int productId, int quantity) => Change(userId, productId, quantity, false);
    private ServiceResult Change(int userId, int productId, int quantity, bool increment)
    {
        if (userId <= 0 || productId <= 0 || quantity <= 0) return ServiceResult.Fail("Invalid item or quantity.");
        var line = Quote(new() { new CartInput { ProductId = productId, Quantity = quantity } })[0];
        if (!line.Available) return ServiceResult.Fail(line.Message);
        return _cart.ChangeQuantity(userId, productId, quantity, line.Stock, increment)
            ? ServiceResult.Ok("Cart updated.") : ServiceResult.Fail("Requested quantity exceeds available stock or the item is no longer in your cart.");
    }
    public ServiceResult RemoveItem(int userId, int productId)
    {
        if (userId <= 0 || productId <= 0) return ServiceResult.Fail("Invalid item.");
        _cart.RemoveForUser(userId, productId);
        return ServiceResult.Ok();
    }
    public ServiceResult MergeLocalCart(int userId, List<CartItem> localItems)
    {
        if (userId <= 0 || localItems.Count > 100 || localItems.Any(x => x.ProductId <= 0 || x.Quantity <= 0))
            return ServiceResult.Fail("Invalid local cart.");
        var input = localItems.GroupBy(x => x.ProductId).Select(g => new CartInput { ProductId = g.Key, Quantity = g.Max(x => x.Quantity) }).ToList();
        var lines = Quote(input);
        var valid = lines.Where(x => x.Available).Select(x => new CartItem { ProductId = x.ProductId, Quantity = x.Quantity }).ToList();
        _cart.Merge(userId, valid);
        return ServiceResult.Ok(lines.Any(x => !x.Available) ? "Some guest items were unavailable and could not be merged. Check your cart." : "Your guest cart has been merged.");
    }
}
