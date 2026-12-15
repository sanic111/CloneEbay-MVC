using BusinessObjects.DTOs;
using DataAccessLayer;
namespace Repositories;
public sealed class BidRepository : IBidRepository
{
    public AuctionSnapshot? GetSnapshot(int productId, int viewerId) => BidDAO.Instance.GetSnapshot(productId, viewerId);
    public BidSubmission PlaceBid(int buyerId, int productId, decimal amount, Guid requestId) => BidDAO.Instance.PlaceBid(buyerId, productId, amount, requestId);
    public List<int> GetDueAuctions(int limit) => BidDAO.Instance.GetDueAuctions(limit);
    public void CloseIfDue(int productId) => BidDAO.Instance.CloseIfDue(productId);
}
