using BusinessObjects.Models;

namespace DataAccessLayer;

/// <summary>Singleton DAO for Coupon. Owner: Member 5.
/// Generic CRUD comes from BaseDAO&lt;T&gt;; add the specific queries (search, filter, ...) below.</summary>
public sealed class CouponDAO : BaseDAO<Coupon>
{
    private static readonly Lazy<CouponDAO> _instance = new(() => new CouponDAO());

    private CouponDAO() { }

    public static CouponDAO Instance => _instance.Value;

    // TODO(Member 5): add Coupon-specific queries here.
}
