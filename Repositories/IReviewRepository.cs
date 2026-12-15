using BusinessObjects.DTOs;
using BusinessObjects.Models;

namespace Repositories;

public interface IReviewRepository : IBaseRepository<Review>
{
    List<Review> GetByReviewer(int reviewerId);
    List<BuyerReviewDto> GetDetailsByReviewer(int reviewerId);
    bool HasReviewed(int reviewerId, int productId);
    bool HasDeliveredPurchase(int reviewerId, int productId);
    List<ReviewableItemDto> GetReviewableItems(int reviewerId);
    string? GetProductTitle(int productId);
    bool DeleteForReviewer(int reviewId, int reviewerId);
}
