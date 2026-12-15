using BusinessObjects.DTOs;
using BusinessObjects.Models;
using Repositories;

namespace Services;

/// <summary>Product reviews (stars + comment). Owner: Member 5.
/// Rules: controllers call this service only; this service calls repositories only (never DbContext).</summary>
public class ReviewService : IReviewService
{
    private readonly IReviewRepository _reviewRepository;

    public ReviewService(IReviewRepository reviewRepository)
    {
        _reviewRepository = reviewRepository;
    }

    public ServiceResult Create(int reviewerId, int productId, int rating, string? comment)
        => throw new NotImplementedException("TODO (Member 5): implement Create");

    public List<Review> GetByReviewer(int reviewerId)
        => throw new NotImplementedException("TODO (Member 5): implement GetByReviewer");
}
