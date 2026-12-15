using BusinessObjects.DTOs;
using BusinessObjects.Helpers;
using Repositories;
namespace Services;
public sealed class OfferService : IOfferService
{
    private readonly IOfferRepository _repo;
    public OfferService(IOfferRepository repo) => _repo = repo;
    public OfferSnapshot? GetSnapshot(int buyerId, int productId) => buyerId > 0 && productId > 0 ? _repo.GetSnapshot(buyerId, productId) : null;
    public OfferSubmission Submit(int buyerId, int productId, decimal amount, Guid requestId)
    {
        if (buyerId <= 0) return new(false, "Sign in to make an offer.");
        if (productId <= 0 || requestId == Guid.Empty || !AuctionRules.ValidAmount(amount))
            return new(false, "Enter a valid USD offer (up to two decimal places).");
        return _repo.Submit(buyerId, productId, amount, requestId);
    }
    public OfferSubmission Withdraw(int buyerId, int productId, int offerId) => buyerId > 0 && productId > 0 && offerId > 0
        ? _repo.Withdraw(buyerId, productId, offerId) : new(false, "Invalid offer request.");
    public List<int> GetDueProducts() => _repo.GetDueProducts(50);
    public void ExpireProduct(int productId) => _repo.ExpireProduct(productId);
}
