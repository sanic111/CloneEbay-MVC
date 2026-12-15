using BusinessObjects.Models;

namespace DataAccessLayer;

/// <summary>Singleton DAO for Notification. Owner: Member 5.
/// Generic CRUD comes from BaseDAO&lt;T&gt;; add the specific queries (search, filter, ...) below.</summary>
public sealed class NotificationDAO : BaseDAO<Notification>
{
    private static readonly Lazy<NotificationDAO> _instance = new(() => new NotificationDAO());

    private NotificationDAO() { }

    public static NotificationDAO Instance => _instance.Value;

    // TODO(Member 5): add Notification-specific queries here.
}
