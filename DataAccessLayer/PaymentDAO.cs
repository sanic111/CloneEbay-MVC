using BusinessObjects.Models;

namespace DataAccessLayer;

/// <summary>Singleton DAO for Payment. Owner: Member 4.
/// Generic CRUD comes from BaseDAO&lt;T&gt;; add the specific queries (search, filter, ...) below.</summary>
public sealed class PaymentDAO : BaseDAO<Payment>
{
    private static readonly Lazy<PaymentDAO> _instance = new(() => new PaymentDAO());

    private PaymentDAO() { }

    public static PaymentDAO Instance => _instance.Value;

    // TODO(Member 4): add Payment-specific queries here.
}
