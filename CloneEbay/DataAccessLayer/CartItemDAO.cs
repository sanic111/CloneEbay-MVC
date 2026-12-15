using BusinessObjects.Models;

namespace DataAccessLayer;

/// <summary>Singleton DAO for CartItem. Owner: Member 3.
/// Generic CRUD comes from BaseDAO&lt;T&gt;; add the specific queries (search, filter, ...) below.</summary>
public sealed class CartItemDAO : BaseDAO<CartItem>
{
    private static readonly Lazy<CartItemDAO> _instance = new(() => new CartItemDAO());

    private CartItemDAO() { }

    public static CartItemDAO Instance => _instance.Value;

    // TODO(Member 3): add CartItem-specific queries here.
}
