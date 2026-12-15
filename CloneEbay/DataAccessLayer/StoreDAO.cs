using BusinessObjects.Models;

namespace DataAccessLayer;

/// <summary>Singleton DAO for Store. Owner: Group 2.
/// Generic CRUD comes from BaseDAO&lt;T&gt;; add the specific queries (search, filter, ...) below.</summary>
public sealed class StoreDAO : BaseDAO<Store>
{
    private static readonly Lazy<StoreDAO> _instance = new(() => new StoreDAO());

    private StoreDAO() { }

    public static StoreDAO Instance => _instance.Value;

    // TODO(Group 2): add Store-specific queries here.
}
