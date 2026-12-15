using BusinessObjects.DTOs;
namespace Repositories;
public interface IBidRepository
{
    AuctionSnapshot? GetSnapshot(int productId, int viewerId);
    BidSubmission PlaceBid(int buyerId, int productId, decimal amount, Guid requestId);
    List<int> GetDueAuctions(int limit);
    void CloseIfDue(int productId);
}
