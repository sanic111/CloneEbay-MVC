using BusinessObjects.DTOs;
namespace Services;
public interface IBidService
{
    AuctionSnapshot? GetSnapshot(int productId, int viewerId);
    BidSubmission PlaceBid(int buyerId, int productId, decimal maximumBid, Guid requestId);
    List<int> GetDueAuctions();
    void CloseIfDue(int productId);
}
