using BusinessObjects.DTOs;
namespace Services;
public interface IOfferService
{
    OfferSnapshot? GetSnapshot(int buyerId, int productId);
    OfferSubmission Submit(int buyerId, int productId, decimal amount, Guid requestId);
    OfferSubmission Withdraw(int buyerId, int productId, int offerId);
    List<int> GetDueProducts();
    void ExpireProduct(int productId);
}
