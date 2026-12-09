using BusinessObjects.Models;

namespace DataAccessLayer;

/// <summary>Singleton DAO for ReturnRequest. Owner: Member 4.
/// Generic CRUD comes from BaseDAO&lt;T&gt;; add the specific queries (search, filter, ...) below.</summary>
public sealed class ReturnRequestDAO : BaseDAO<ReturnRequest>
{
    private static readonly Lazy<ReturnRequestDAO> _instance = new(() => new ReturnRequestDAO());

    private ReturnRequestDAO() { }

    public static ReturnRequestDAO Instance => _instance.Value;

    // TODO(Member 4): add ReturnRequest-specific queries here.
}
