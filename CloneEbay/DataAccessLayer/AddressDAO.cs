using BusinessObjects.Models;

namespace DataAccessLayer;

/// <summary>Singleton DAO for Address. Owner: Member 3.
/// Generic CRUD comes from BaseDAO&lt;T&gt;; add the specific queries (search, filter, ...) below.</summary>
public sealed class AddressDAO : BaseDAO<Address>
{
    private static readonly Lazy<AddressDAO> _instance = new(() => new AddressDAO());

    private AddressDAO() { }

    public static AddressDAO Instance => _instance.Value;

    // TODO(Member 3): add Address-specific queries here.
}
