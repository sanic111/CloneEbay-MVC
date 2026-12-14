using BusinessObjects.DTOs;
using BusinessObjects.Helpers;
using BusinessObjects.Models;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer;

/// <summary>
/// Singleton DAO for Product (Member 2). All read queries are AsNoTracking + projected to DTOs
/// (only the needed columns) and paged in SQL (Skip/Take) so the list / detail pages stay fast.
/// </summary>
public sealed class ProductDAO : BaseDAO<Product>
{
    private static readonly Lazy<ProductDAO> _instance = new(() => new ProductDAO());

    private ProductDAO() { }

    public static ProductDAO Instance => _instance.Value;

    /// <summary>Shared projection: Product -> list item (rating, review count, stock computed in SQL).</summary>
    private static List<ProductListItem> Project(CloneEbayContext db, IQueryable<Product> query)
    {
        var rows = query.Select(p => new
        {
            p.Id,
            p.Title,
            p.Price,
            p.Images,
            p.CategoryId,
            CategoryName = p.Category != null ? p.Category.Name : null,
            SellerName = p.Seller != null ? p.Seller.Username : null,
            p.IsAuction,
            p.AuctionEndTime,
            p.BuyItNowPrice,
            p.BestOfferEnabled,
            p.ReservePrice,
            p.SellerId,
            BidCount = db.Bids.Count(b => b.ProductId == p.Id),
            AuctionClosed = db.AuctionResults.Any(a => a.ProductId == p.Id),
            Rating = p.Reviews.Average(r => (double?)r.Rating),
            ReviewCount = p.Reviews.Count(),
            Stock = p.Inventories.Sum(i => i.Quantity ?? 0)
        }).ToList();

        var auctionIds = rows.Where(x => x.IsAuction == true).Select(x => x.Id).ToList();
        var auctionBids = auctionIds.Count == 0 ? new List<Bid>() : db.Bids.AsNoTracking()
            .Where(b => b.ProductId.HasValue && auctionIds.Contains(b.ProductId.Value)).ToList();
        var bidLookup = auctionBids.ToLookup(b => b.ProductId!.Value);
        var finalPrices = auctionIds.Count == 0 ? new Dictionary<int, decimal?>() : db.AuctionResults.AsNoTracking()
            .Where(a => auctionIds.Contains(a.ProductId)).ToDictionary(a => a.ProductId, a => a.FinalPrice);

        return rows.Select(x => new ProductListItem
        {
            Id = x.Id,
            Title = x.Title ?? "",
            Price = x.Price ?? 0m,
            ImageUrl = ImageHelper.First(x.Images),
            CategoryId = x.CategoryId,
            CategoryName = x.CategoryName,
            SellerName = x.SellerName,
            IsAuction = x.IsAuction ?? false,
            AuctionEndTime = x.AuctionEndTime,
            BuyItNowPrice = x.BuyItNowPrice,
            BestOfferEnabled = x.BestOfferEnabled,
            BidCount = x.BidCount,
            CurrentBid = x.IsAuction == true ? (finalPrices.TryGetValue(x.Id, out var final) && final.HasValue ? final.Value :
                AuctionRules.Calculate(x.Price ?? 0m, x.ReservePrice, bidLookup[x.Id].Where(b => b.BidderId != x.SellerId && b.BidTime.HasValue && b.BidTime < x.AuctionEndTime)).CurrentPrice) : null,
            AuctionClosed = x.AuctionClosed,
            AverageRating = x.Rating,
            ReviewCount = x.ReviewCount,
            Stock = x.Stock
        }).ToList();
    }

    /// <summary>Search + filter (category, price range, name) + sort + paging.</summary>
    public PagedResult<ProductListItem> Search(ProductListQuery q)
    {
        using var db = NewContext();

        IQueryable<Product> query = db.Products.AsNoTracking().Where(p => p.IsActive);

        if (!string.IsNullOrWhiteSpace(q.Keyword))
        {
            var keyword = q.Keyword.Trim();
            query = query.Where(p => p.Title != null && p.Title.Contains(keyword));
        }
        if (q.CategoryId.HasValue)
        {
            var categoryId = q.CategoryId.Value;
            query = query.Where(p => p.CategoryId == categoryId);
        }
        if (q.MinPrice.HasValue)
        {
            var min = q.MinPrice.Value;
            query = query.Where(p => p.Price >= min);
        }
        if (q.MaxPrice.HasValue)
        {
            var max = q.MaxPrice.Value;
            query = query.Where(p => p.Price <= max);
        }

        var total = query.Count();

        // ThenBy(Id) keeps the order stable between pages
        IOrderedQueryable<Product> ordered = q.SortBy switch
        {
            "price_asc" => query.OrderBy(p => p.Price).ThenBy(p => p.Id),
            "price_desc" => query.OrderByDescending(p => p.Price).ThenBy(p => p.Id),
            "title" => query.OrderBy(p => p.Title).ThenBy(p => p.Id),
            _ => query.OrderByDescending(p => p.Id)
        };

        var page = q.Page < 1 ? 1 : q.Page;
        var items = Project(db, ordered.Skip((page - 1) * q.PageSize).Take(q.PageSize));

        return new PagedResult<ProductListItem>
        {
            Items = items,
            Page = page,
            PageSize = q.PageSize,
            TotalItems = total
        };
    }

    public List<ProductListItem> GetLatest(int take)
    {
        using var db = NewContext();
        return Project(db, db.Products.AsNoTracking().Where(p => p.IsActive).OrderByDescending(p => p.Id).Take(take));
    }

    /// <summary>Other visible products of the same category.</summary>
    public List<ProductListItem> GetRelated(int productId, int? categoryId, int take)
    {
        if (!categoryId.HasValue) return new List<ProductListItem>();
        var cid = categoryId.Value;

        using var db = NewContext();
        return Project(db, db.Products.AsNoTracking()
            .Where(p => p.IsActive && p.Id != productId && p.CategoryId == cid)
            .OrderByDescending(p => p.Id)
            .Take(take));
    }

    /// <summary>Product page: product + seller/store + rating + latest reviews. Null when missing or hidden.</summary>
    public ProductDetail? GetDetail(int id, int reviewTake = 20)
    {
        using var db = NewContext();

        var p = db.Products.AsNoTracking()
            .Where(x => x.Id == id && x.IsActive)
            .Select(x => new
            {
                x.Id,
                x.Title,
                x.Description,
                x.Price,
                x.Images,
                x.CategoryId,
                CategoryName = x.Category != null ? x.Category.Name : null,
                x.SellerId,
                SellerName = x.Seller != null ? x.Seller.Username : null,
                x.IsAuction,
                x.AuctionEndTime,
                x.BuyItNowPrice,
                x.BestOfferEnabled,
                x.ReservePrice,
                BidCount = db.Bids.Count(b => b.ProductId == x.Id),
                AuctionClosed = db.AuctionResults.Any(a => a.ProductId == x.Id),
                Rating = x.Reviews.Average(r => (double?)r.Rating),
                ReviewCount = x.Reviews.Count(),
                Stock = x.Inventories.Sum(i => i.Quantity ?? 0)
            })
            .FirstOrDefault();

        if (p == null) return null;

        var reviews = db.Reviews.AsNoTracking()
            .Where(r => r.ProductId == id)
            .OrderByDescending(r => r.CreatedAt)
            .Take(reviewTake)
            .Select(r => new ReviewItem
            {
                Id = r.Id,
                ReviewerName = r.Reviewer != null ? r.Reviewer.Username : null,
                Rating = r.Rating ?? 0,
                Comment = r.Comment,
                CreatedAt = r.CreatedAt
            })
            .ToList();

        string? storeName = null;
        string? storeDescription = null;
        if (p.SellerId.HasValue)
        {
            var sellerId = p.SellerId.Value;
            var store = db.Stores.AsNoTracking()
                .Where(s => s.SellerId == sellerId)
                .Select(s => new { s.StoreName, s.Description })
                .FirstOrDefault();
            storeName = store?.StoreName;
            storeDescription = store?.Description;
        }

        decimal? currentBid = null;
        if (p.IsAuction == true)
        {
            var bids = db.Bids.AsNoTracking().Where(b => b.ProductId == id && b.BidderId != p.SellerId && b.BidTime != null && b.BidTime < p.AuctionEndTime).ToList();
            var result = db.AuctionResults.AsNoTracking().SingleOrDefault(a => a.ProductId == id);
            currentBid = result?.FinalPrice ?? AuctionRules.Calculate(p.Price ?? 0m, p.ReservePrice, bids).CurrentPrice;
        }
        return new ProductDetail
        {
            Id = p.Id,
            Title = p.Title ?? "",
            Description = p.Description,
            Price = p.Price ?? 0m,
            Images = ImageHelper.Parse(p.Images),
            CategoryId = p.CategoryId,
            CategoryName = p.CategoryName,
            SellerId = p.SellerId,
            SellerName = p.SellerName,
            StoreName = storeName,
            StoreDescription = storeDescription,
            IsAuction = p.IsAuction ?? false,
            AuctionEndTime = p.AuctionEndTime,
            BuyItNowPrice = p.BuyItNowPrice,
            BestOfferEnabled = p.BestOfferEnabled,
            BidCount = p.BidCount,
            CurrentBid = currentBid,
            AuctionClosed = p.AuctionClosed,
            Stock = p.Stock,
            AverageRating = p.Rating,
            ReviewCount = p.ReviewCount,
            Reviews = reviews
        };
    }
}
