using BusinessObjects.DTOs;
using BusinessObjects.Models;
using DataAccessLayer;

namespace Repositories;

public class ReviewRepository : IReviewRepository
{
    public List<Review> GetAll() => ReviewDAO.Instance.GetAll();
    public Review? GetById(int id) => ReviewDAO.Instance.GetById(id);
    public Review Add(Review entity) => ReviewDAO.Instance.Add(entity);
    public bool Update(Review entity) => ReviewDAO.Instance.Update(entity);
    public bool Delete(int id) => ReviewDAO.Instance.Delete(id);

    public List<Review> GetByReviewer(int reviewerId) => ReviewDAO.Instance.GetByReviewer(reviewerId);
    public List<BuyerReviewDto> GetDetailsByReviewer(int reviewerId) => ReviewDAO.Instance.GetDetailsByReviewer(reviewerId);
    public bool HasReviewed(int reviewerId, int productId) => ReviewDAO.Instance.HasReviewed(reviewerId, productId);
    public bool HasDeliveredPurchase(int reviewerId, int productId) => ReviewDAO.Instance.HasDeliveredPurchase(reviewerId, productId);
    public List<ReviewableItemDto> GetReviewableItems(int reviewerId) => ReviewDAO.Instance.GetReviewableItems(reviewerId);
    public string? GetProductTitle(int productId) => ReviewDAO.Instance.GetProductTitle(productId);
    public bool DeleteForReviewer(int reviewId, int reviewerId) => ReviewDAO.Instance.DeleteForReviewer(reviewId, reviewerId);
}
