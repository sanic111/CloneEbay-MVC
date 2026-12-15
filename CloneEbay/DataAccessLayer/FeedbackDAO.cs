using BusinessObjects.Models;

namespace DataAccessLayer;

/// <summary>Singleton DAO for Feedback. Owner: Group 2.
/// Generic CRUD comes from BaseDAO&lt;T&gt;; add the specific queries (search, filter, ...) below.</summary>
public sealed class FeedbackDAO : BaseDAO<Feedback>
{
    private static readonly Lazy<FeedbackDAO> _instance = new(() => new FeedbackDAO());

    private FeedbackDAO() { }

    public static FeedbackDAO Instance => _instance.Value;

    // TODO(Group 2): add Feedback-specific queries here.
}
