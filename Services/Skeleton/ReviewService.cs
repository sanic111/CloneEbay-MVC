using BusinessObjects.DTOs;
using BusinessObjects.Models;
using Repositories;

namespace Services;

/// <summary>Product reviews (stars + comment). Owner: Member 5.
/// Rules: controllers call this service only; this service calls repositories only (never DbContext).</summary>
public class ReviewService : IReviewService
{
    private readonly IReviewRepository _reviewRepository;
    private readonly INotificationService? _notificationService;

    public ReviewService(IReviewRepository reviewRepository, INotificationService? notificationService = null)
    {
        _reviewRepository = reviewRepository;
        _notificationService = notificationService;
    }

    public ServiceResult Create(int reviewerId, int productId, int rating, string? comment)
    {
        if (reviewerId <= 0 || productId <= 0)
            return ServiceResult.Fail("Invalid reviewer or product.");

        if (rating < 1 || rating > 5)
            return ServiceResult.Fail("Please choose a rating between 1 and 5 stars.");

        var trimmedComment = comment?.Trim();
        if (!string.IsNullOrEmpty(trimmedComment) && trimmedComment.Length > 1000)
            return ServiceResult.Fail("Review comment must be 1000 characters or fewer.");

        if (!_reviewRepository.HasDeliveredPurchase(reviewerId, productId))
            return ServiceResult.Fail("You can only review products from delivered orders.");

        if (_reviewRepository.HasReviewed(reviewerId, productId))
            return ServiceResult.Fail("You have already reviewed this product.");

        _reviewRepository.Add(new Review
        {
            ProductId = productId,
            ReviewerId = reviewerId,
            Rating = rating,
            Comment = string.IsNullOrEmpty(trimmedComment) ? null : trimmedComment,
            CreatedAt = DateTime.UtcNow
        });

        var productTitle = _reviewRepository.GetProductTitle(productId) ?? $"Product #{productId}";
        _notificationService?.Push(
            reviewerId,
            NotificationTypes.Feedback,
            $"Review published for {productTitle}",
            $"Thanks for sharing your {rating}-star review on {productTitle}.");

        return ServiceResult.Ok("Thank you! Your review has been published.");
    }

    public List<Review> GetByReviewer(int reviewerId)
        => reviewerId <= 0 ? new List<Review>() : _reviewRepository.GetByReviewer(reviewerId);

    public List<BuyerReviewDto> GetDetailsByReviewer(int reviewerId)
        => reviewerId <= 0 ? new List<BuyerReviewDto>() : _reviewRepository.GetDetailsByReviewer(reviewerId);

    public List<ReviewableItemDto> GetReviewableItems(int reviewerId)
        => reviewerId <= 0 ? new List<ReviewableItemDto>() : _reviewRepository.GetReviewableItems(reviewerId);

    public bool CanReview(int reviewerId, int productId)
        => reviewerId > 0
           && productId > 0
           && _reviewRepository.HasDeliveredPurchase(reviewerId, productId)
           && !_reviewRepository.HasReviewed(reviewerId, productId);

    public ServiceResult Delete(int reviewerId, int reviewId)
    {
        if (reviewerId <= 0 || reviewId <= 0)
            return ServiceResult.Fail("Invalid review request.");

        return _reviewRepository.DeleteForReviewer(reviewId, reviewerId)
            ? ServiceResult.Ok("Your review has been deleted.")
            : ServiceResult.Fail("Review not found.");
    }
}
