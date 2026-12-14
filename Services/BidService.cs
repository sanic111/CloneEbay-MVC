using BusinessObjects.DTOs;
using BusinessObjects.Helpers;
using Repositories;
namespace Services;
public sealed class BidService : IBidService
{
    private readonly IBidRepository _repo;
    public BidService(IBidRepository repo) => _repo = repo;
    public AuctionSnapshot? GetSnapshot(int productId, int viewerId) => productId > 0 ? _repo.GetSnapshot(productId, viewerId) : null;
    public BidSubmission PlaceBid(int buyerId, int productId, decimal maximumBid, Guid requestId)
    {
        if (buyerId <= 0) return new(false, "Sign in to place a bid.");
        if (productId <= 0 || requestId == Guid.Empty || !AuctionRules.ValidAmount(maximumBid))
            return new(false, "Enter a valid USD maximum bid (up to two decimal places).");
        return _repo.PlaceBid(buyerId, productId, maximumBid, requestId);
    }
    public List<int> GetDueAuctions() => _repo.GetDueAuctions(50);
    public void CloseIfDue(int productId) => _repo.CloseIfDue(productId);
}
