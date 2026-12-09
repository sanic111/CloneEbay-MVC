using BusinessObjects.Models;

namespace DataAccessLayer;

/// <summary>Singleton DAO for Order. Owner: Member 3.
/// Generic CRUD comes from BaseDAO&lt;T&gt;; add the specific queries (search, filter, ...) below.</summary>
public sealed class OrderDAO : BaseDAO<Order>
{
    private static readonly Lazy<OrderDAO> _instance = new(() => new OrderDAO());

    private OrderDAO() { }

    public static OrderDAO Instance => _instance.Value;

    // TODO(Member 3): add Order-specific queries here.
}
