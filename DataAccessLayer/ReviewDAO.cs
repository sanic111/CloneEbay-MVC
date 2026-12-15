using BusinessObjects.Models;

namespace DataAccessLayer;

/// <summary>Singleton DAO for Review. Owner: Member 5.
/// Generic CRUD comes from BaseDAO&lt;T&gt;; add the specific queries (search, filter, ...) below.</summary>
public sealed class ReviewDAO : BaseDAO<Review>
{
    private static readonly Lazy<ReviewDAO> _instance = new(() => new ReviewDAO());

    private ReviewDAO() { }

    public static ReviewDAO Instance => _instance.Value;

    // TODO(Member 5): add Review-specific queries here.
}
