using BusinessObjects.Models;

namespace DataAccessLayer;

/// <summary>Singleton DAO for Bid. Owner: Later.
/// Generic CRUD comes from BaseDAO&lt;T&gt;; add the specific queries (search, filter, ...) below.</summary>
public sealed class BidDAO : BaseDAO<Bid>
{
    private static readonly Lazy<BidDAO> _instance = new(() => new BidDAO());

    private BidDAO() { }

    public static BidDAO Instance => _instance.Value;

    // TODO(Later): add Bid-specific queries here.
}
