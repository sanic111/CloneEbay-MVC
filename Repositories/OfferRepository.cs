using BusinessObjects.DTOs;
using DataAccessLayer;
namespace Repositories;
public sealed class OfferRepository : IOfferRepository
{
    private readonly OfferDAO _dao = OfferDAO.Instance;
    public OfferSnapshot? GetSnapshot(int buyerId, int productId) => _dao.GetSnapshot(buyerId, productId);
    public OfferSubmission Submit(int buyerId, int productId, decimal amount, Guid requestId) => _dao.Submit(buyerId, productId, amount, requestId);
    public OfferSubmission Withdraw(int buyerId, int productId, int offerId) => _dao.Withdraw(buyerId, productId, offerId);
    public List<int> GetDueProducts(int limit) => _dao.GetDueProducts(limit);
    public void ExpireProduct(int productId) => _dao.ExpireProduct(productId);
}
