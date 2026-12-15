using BusinessObjects.DTOs;
namespace Repositories;
public interface IOfferRepository
{
    OfferSnapshot? GetSnapshot(int buyerId, int productId);
    OfferSubmission Submit(int buyerId, int productId, decimal amount, Guid requestId);
    OfferSubmission Withdraw(int buyerId, int productId, int offerId);
    List<int> GetDueProducts(int limit);
    void ExpireProduct(int productId);
}
