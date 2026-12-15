using System.Data;
using BusinessObjects.Models;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer;

public sealed class CartItemDAO : BaseDAO<CartItem>
{
    private static readonly Lazy<CartItemDAO> _instance = new(() => new CartItemDAO());
    private CartItemDAO() { }
    public static CartItemDAO Instance => _instance.Value;

    public List<CartItem> GetByUser(int userId)
    {
        using var db = NewContext();
        return db.CartItems.AsNoTracking().Where(x => x.UserId == userId).OrderByDescending(x => x.AddedAt).ToList();
    }

    // A serializable transaction protects the unique user/product pair against concurrent inserts.
    private static T Write<T>(Func<CloneEbayContext, T> action)
    {
        using var context = NewContext();
        return context.Database.CreateExecutionStrategy().Execute(() =>
        {
            using var db = NewContext();
            using var tx = db.Database.BeginTransaction(IsolationLevel.Serializable);
            var result = action(db);
            db.SaveChanges();
            tx.Commit();
            return result;
        });
    }

    public bool ChangeQuantity(int userId, int productId, int quantity, int stock, bool increment) => Write(db =>
    {
        var item = db.CartItems.SingleOrDefault(x => x.UserId == userId && x.ProductId == productId);
        long next = increment ? (long)(item?.Quantity ?? 0) + quantity : quantity;
        if (next < 1 || next > stock || (!increment && item == null)) return false;
        if (item == null)
            db.CartItems.Add(new CartItem { UserId = userId, ProductId = productId, Quantity = (int)next, AddedAt = DateTime.UtcNow });
        else item.Quantity = (int)next;
        return true;
    });

    public void RemoveForUser(int userId, int productId) => Write(db =>
    {
        var item = db.CartItems.SingleOrDefault(x => x.UserId == userId && x.ProductId == productId);
        if (item != null) db.CartItems.Remove(item);
        return true;
    });

    // Merge uses max(existing, incoming), so repeating a merge after a lost response cannot double quantities.
    public void Merge(int userId, List<CartItem> items) => Write(db =>
    {
        var current = db.CartItems.Where(x => x.UserId == userId).ToDictionary(x => x.ProductId);
        foreach (var incoming in items)
        {
            if (current.TryGetValue(incoming.ProductId, out var existing))
                existing.Quantity = Math.Max(existing.Quantity, incoming.Quantity);
            else db.CartItems.Add(new CartItem { UserId = userId, ProductId = incoming.ProductId, Quantity = incoming.Quantity, AddedAt = DateTime.UtcNow });
        }
        return true;
    });
}
