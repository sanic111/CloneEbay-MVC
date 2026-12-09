using BusinessObjects.Models;

namespace DataAccessLayer;

/// <summary>Singleton DAO for Dispute. Owner: Group 5.
/// Generic CRUD comes from BaseDAO&lt;T&gt;; add the specific queries (search, filter, ...) below.</summary>
public sealed class DisputeDAO : BaseDAO<Dispute>
{
    private static readonly Lazy<DisputeDAO> _instance = new(() => new DisputeDAO());

    private DisputeDAO() { }

    public static DisputeDAO Instance => _instance.Value;

    // TODO(Group 5): add Dispute-specific queries here.
}
