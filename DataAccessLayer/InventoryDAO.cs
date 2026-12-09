using BusinessObjects.Models;

namespace DataAccessLayer;

/// <summary>Singleton DAO for Inventory. Owner: Member 3.
/// Generic CRUD comes from BaseDAO&lt;T&gt;; add the specific queries (search, filter, ...) below.</summary>
public sealed class InventoryDAO : BaseDAO<Inventory>
{
    private static readonly Lazy<InventoryDAO> _instance = new(() => new InventoryDAO());

    private InventoryDAO() { }

    public static InventoryDAO Instance => _instance.Value;

    // TODO(Member 3): add Inventory-specific queries here.
}
