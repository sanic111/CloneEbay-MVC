using BusinessObjects.DTOs;
using BusinessObjects.Helpers;
using BusinessObjects.Models;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer;

/// <summary>Singleton DAO for Review. Owner: Member 5.</summary>
public sealed class ReviewDAO : BaseDAO<Review>
{
    private static readonly Lazy<ReviewDAO> _instance = new(() => new ReviewDAO());

    private ReviewDAO() { }

    public static ReviewDAO Instance => _instance.Value;

    public List<Review> GetByReviewer(int reviewerId)
    {
        using var db = NewContext();
        return db.Reviews.AsNoTracking()
            .Include(r => r.Product)
            .Where(r => r.ReviewerId == reviewerId)
            .OrderByDescending(r => r.CreatedAt)
            .ThenByDescending(r => r.Id)
            .ToList();
    }

    public List<BuyerReviewDto> GetDetailsByReviewer(int reviewerId)
    {
        using var db = NewContext();
        var rows = (from r in db.Reviews.AsNoTracking()
                    join p in db.Products.AsNoTracking() on r.ProductId equals p.Id into pg
                    from p in pg.DefaultIfEmpty()
                    where r.ReviewerId == reviewerId
                    orderby r.CreatedAt descending, r.Id descending
                    select new
                    {
                        r.Id,
                        ProductId = r.ProductId ?? 0,
                        ProductTitle = p != null && p.Title != null ? p.Title : $"Product #{r.ProductId}",
                        ProductImages = p != null ? p.Images : null,
                        Rating = r.Rating ?? 0,
                        r.Comment,
                        r.CreatedAt
                    }).ToList();

        return rows.Select(x => new BuyerReviewDto
        {
            Id = x.Id,
            ProductId = x.ProductId,
            ProductTitle = x.ProductTitle,
            ProductImage = ImageHelper.First(x.ProductImages),
            Rating = x.Rating,
            Comment = x.Comment,
            CreatedAt = x.CreatedAt
        }).ToList();
    }

    public bool HasReviewed(int reviewerId, int productId)
    {
        using var db = NewContext();
        return db.Reviews.AsNoTracking()
            .Any(r => r.ReviewerId == reviewerId && r.ProductId == productId);
    }

    public bool HasDeliveredPurchase(int reviewerId, int productId)
    {
        using var db = NewContext();
        return (from o in db.Orders.AsNoTracking()
                join i in db.OrderItems.AsNoTracking() on o.Id equals i.OrderId
                where o.BuyerId == reviewerId
                      && o.Status != null && o.Status.ToLower() == "delivered"
                      && i.ProductId == productId
                select i.Id).Any();
    }

    public List<ReviewableItemDto> GetReviewableItems(int reviewerId)
    {
        using var db = NewContext();
        var reviewedProductIds = db.Reviews.AsNoTracking()
            .Where(r => r.ReviewerId == reviewerId && r.ProductId != null)
            .Select(r => r.ProductId!.Value)
            .ToHashSet();

        var deliveredItems = (from o in db.Orders.AsNoTracking()
                              join i in db.OrderItems.AsNoTracking() on o.Id equals i.OrderId
                              join p in db.Products.AsNoTracking() on i.ProductId equals p.Id into pg
                              from p in pg.DefaultIfEmpty()
                              where o.BuyerId == reviewerId
                                    && o.Status != null && o.Status.ToLower() == "delivered"
                                    && i.ProductId != null
                              orderby o.OrderDate descending, o.Id descending
                              select new
                              {
                                  OrderId = o.Id,
                                  o.OrderDate,
                                  ProductId = i.ProductId!.Value,
                                  ProductTitle = p != null && p.Title != null ? p.Title : $"Product #{i.ProductId}",
                                  ProductImages = p != null ? p.Images : null,
                                  UnitPrice = i.UnitPrice ?? 0m
                              }).ToList();

        var seenProducts = new HashSet<int>();
        var result = new List<ReviewableItemDto>();
        foreach (var item in deliveredItems)
        {
            if (reviewedProductIds.Contains(item.ProductId) || !seenProducts.Add(item.ProductId))
                continue;

            result.Add(new ReviewableItemDto
            {
                OrderId = item.OrderId,
                OrderDate = item.OrderDate,
                ProductId = item.ProductId,
                ProductTitle = item.ProductTitle,
                ProductImage = ImageHelper.First(item.ProductImages),
                UnitPrice = item.UnitPrice
            });
        }

        return result;
    }

    public string? GetProductTitle(int productId)
    {
        using var db = NewContext();
        return db.Products.AsNoTracking()
            .Where(p => p.Id == productId)
            .Select(p => p.Title)
            .FirstOrDefault();
    }

    public bool DeleteForReviewer(int reviewId, int reviewerId)
    {
        using var db = NewContext();
        var review = db.Reviews.FirstOrDefault(r => r.Id == reviewId && r.ReviewerId == reviewerId);
        if (review == null) return false;
        db.Reviews.Remove(review);
        return db.SaveChanges() > 0;
    }
}
