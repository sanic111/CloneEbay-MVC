using BusinessObjects.Models;

namespace DataAccessLayer;

/// <summary>Singleton DAO for Message. Owner: Group 5.
/// Generic CRUD comes from BaseDAO&lt;T&gt;; add the specific queries (search, filter, ...) below.</summary>
public sealed class MessageDAO : BaseDAO<Message>
{
    private static readonly Lazy<MessageDAO> _instance = new(() => new MessageDAO());

    private MessageDAO() { }

    public static MessageDAO Instance => _instance.Value;

    // TODO(Group 5): add Message-specific queries here.
}
