using BusinessObjects.Models;

namespace DataAccessLayer;

/// <summary>Singleton DAO for ShippingInfo. Owner: Member 4.
/// Generic CRUD comes from BaseDAO&lt;T&gt;; add the specific queries (search, filter, ...) below.</summary>
public sealed class ShippingInfoDAO : BaseDAO<ShippingInfo>
{
    private static readonly Lazy<ShippingInfoDAO> _instance = new(() => new ShippingInfoDAO());

    private ShippingInfoDAO() { }

    public static ShippingInfoDAO Instance => _instance.Value;

    // TODO(Member 4): add ShippingInfo-specific queries here.
}
