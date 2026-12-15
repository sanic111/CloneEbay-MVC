using BusinessObjects.DTOs;
using BusinessObjects.Models;

namespace Services;

/// <summary>Product reviews (stars + comment). Owner: Member 5.</summary>
public interface IReviewService
{
    ServiceResult Create(int reviewerId, int productId, int rating, string? comment);
    List<Review> GetByReviewer(int reviewerId);
}
