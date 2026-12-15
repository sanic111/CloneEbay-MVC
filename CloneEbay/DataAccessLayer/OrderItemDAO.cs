using BusinessObjects.Models;

namespace DataAccessLayer;

/// <summary>Singleton DAO for OrderItem. Owner: Member 3.
/// Generic CRUD comes from BaseDAO&lt;T&gt;; add the specific queries (search, filter, ...) below.</summary>
public sealed class OrderItemDAO : BaseDAO<OrderItem>
{
    private static readonly Lazy<OrderItemDAO> _instance = new(() => new OrderItemDAO());

    private OrderItemDAO() { }

    public static OrderItemDAO Instance => _instance.Value;

    // TODO(Member 3): add OrderItem-specific queries here.
}
