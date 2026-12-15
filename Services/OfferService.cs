using BusinessObjects.DTOs;
using BusinessObjects.Helpers;
using Repositories;

namespace Services;

public sealed class OfferService : IOfferService
{
    private readonly IOfferRepository _repo;
    private readonly INotificationService? _notifications;

    public OfferService(IOfferRepository repo, INotificationService? notifications = null)
    {
        _repo = repo;
        _notifications = notifications;
    }

    public OfferSnapshot? GetSnapshot(int buyerId, int productId) => buyerId > 0 && productId > 0 ? _repo.GetSnapshot(buyerId, productId) : null;

    public OfferSubmission Submit(int buyerId, int productId, decimal amount, Guid requestId)
    {
        if (buyerId <= 0) return new(false, "Sign in to make an offer.");
        if (productId <= 0 || requestId == Guid.Empty || !AuctionRules.ValidAmount(amount))
            return new(false, "Enter a valid USD offer (up to two decimal places).");

        var result = _repo.Submit(buyerId, productId, amount, requestId);
        if (result.Success)
        {
            _notifications?.Push(
                buyerId,
                NotificationTypes.Order,
                $"Best Offer update on item #{productId}",
                result.Message);
        }
        return result;
    }

    public OfferSubmission Withdraw(int buyerId, int productId, int offerId)
    {
        if (buyerId <= 0 || productId <= 0 || offerId <= 0)
            return new(false, "Invalid offer request.");

        var result = _repo.Withdraw(buyerId, productId, offerId);
        if (result.Success)
        {
            _notifications?.Push(
                buyerId,
                NotificationTypes.Order,
                $"Offer #{offerId} withdrawn",
                result.Message);
        }
        return result;
    }

    public List<int> GetDueProducts() => _repo.GetDueProducts(50);
    public void ExpireProduct(int productId) => _repo.ExpireProduct(productId);
}
