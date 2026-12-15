using System.Linq.Expressions;
using System.Text.Json;
using BusinessObjects.DTOs;
using BusinessObjects.Helpers;
using BusinessObjects.Models;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer;

/// <summary>
/// Singleton DAO for Product (Member 2). All read queries are AsNoTracking + projected to DTOs
/// (only the needed columns) and paged in SQL (Skip/Take) so the list / detail pages stay fast.
/// The Advanced search filters and the eBay-style product page (seller profile, feedback, coupon) live here too.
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
            StoreName = db.Stores.Where(s => s.SellerId == p.SellerId).Select(s => s.StoreName).FirstOrDefault(),
            p.IsAuction,
            p.AuctionEndTime,
            p.BuyItNowPrice,
            p.BestOfferEnabled,
            p.ReservePrice,
            p.SellerId,
            p.ItemCondition,
            p.Brand,
            p.ListPrice,
            p.FreeShipping,
            p.ShippingCost,
            p.AuthorizedSeller,
            p.Variants,
            p.SoldCount,
            p.ItemLocation,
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
            SellerId = x.SellerId,
            StoreName = x.StoreName,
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
            Stock = x.Stock,
            ItemCondition = x.ItemCondition,
            Brand = x.Brand,
            ListPrice = x.ListPrice,
            FreeShipping = x.FreeShipping,
            ShippingCost = x.ShippingCost,
            AuthorizedSeller = x.AuthorizedSeller,
            HasVariants = !string.IsNullOrWhiteSpace(x.Variants),
            SoldCount = x.SoldCount,
            ItemLocation = x.ItemLocation
        }).ToList();
    }

    // ------------------------------------------------------------------ filters (Advanced search)

    private sealed class Rebind : ExpressionVisitor
    {
        private readonly ParameterExpression _from, _to;
        public Rebind(ParameterExpression from, ParameterExpression to) { _from = from; _to = to; }
        protected override Expression VisitParameter(ParameterExpression node) => node == _from ? _to : base.VisitParameter(node);
    }

    /// <summary>Joins predicates with AND / OR (an empty list matches everything).</summary>
    private static Expression<Func<Product, bool>> Combine(IEnumerable<Expression<Func<Product, bool>>> parts, bool and)
    {
        var p = Expression.Parameter(typeof(Product), "p");
        Expression? body = null;
        foreach (var part in parts)
        {
            var b = new Rebind(part.Parameters[0], p).Visit(part.Body)!;
            body = body == null ? b : and ? Expression.AndAlso(body, b) : Expression.OrElse(body, b);
        }
        return Expression.Lambda<Func<Product, bool>>(body ?? Expression.Constant(true), p);
    }

    private static Expression<Func<Product, bool>> TermMatch(string term, bool inDescription)
    {
        var t = term;
        if (inDescription)
            return p => (p.Title != null && p.Title.Contains(t)) || (p.Description != null && p.Description.Contains(t));
        return p => p.Title != null && p.Title.Contains(t);
    }

    private static Expression<Func<Product, bool>> SellerMatch(CloneEbayContext db, string term)
    {
        var t = term;
        return p => (p.Seller != null && p.Seller.Username != null && p.Seller.Username.Contains(t))
                    || db.Stores.Any(s => s.SellerId == p.SellerId && s.StoreName != null && s.StoreName.Contains(t));
    }

    private static IQueryable<Product> ApplyFilters(CloneEbayContext db, IQueryable<Product> query, ProductListQuery q, DateTime now)
    {
        // ---- keywords
        if (!string.IsNullOrWhiteSpace(q.Keyword))
        {
            var keyword = q.Keyword.Trim();
            if (q.KeywordMode == "exact")
                query = query.Where(TermMatch(keyword, q.InDescription));
            else
            {
                var parts = TextHelper.Words(keyword).Select(w => TermMatch(w, q.InDescription)).ToList();
                query = query.Where(Combine(parts, and: q.KeywordMode != "any"));
            }
        }
        var excluded = TextHelper.Words(q.Exclude);
        if (excluded.Count > 0)
        {
            var any = Combine(excluded.Select(w => TermMatch(w, q.InDescription)), and: false);
            query = query.Where(Expression.Lambda<Func<Product, bool>>(Expression.Not(any.Body), any.Parameters));
        }

        // ---- category / price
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

        // ---- search including
        if (q.Completed)
            query = query.Where(p => (p.IsAuction == true && (p.AuctionEndTime <= now || db.AuctionResults.Any(a => a.ProductId == p.Id)))
                                     || p.Inventories.Sum(i => i.Quantity ?? 0) <= 0);
        if (q.SoldOnly)
            query = query.Where(p => p.SoldCount > 0 || db.OrderItems.Any(oi => oi.ProductId == p.Id)
                                     || db.AuctionResults.Any(a => a.ProductId == p.Id && a.Outcome != "NoSale"));

        // ---- buying format / condition
        switch (q.Format)
        {
            case "offers": query = query.Where(p => p.BestOfferEnabled); break;
            case "auction": query = query.Where(p => p.IsAuction == true); break;
            case "buynow": query = query.Where(p => p.IsAuction != true || p.BuyItNowPrice != null); break;
            case "classified": query = query.Where(p => false); break; // this site has no classified ads
        }
        switch (q.Condition)
        {
            case "new": query = query.Where(p => p.ItemCondition != null && p.ItemCondition.StartsWith("New")); break;
            case "used": query = query.Where(p => p.ItemCondition != null && (p.ItemCondition.StartsWith("Used") || p.ItemCondition.StartsWith("Pre-owned"))); break;
            case "unspecified": query = query.Where(p => p.ItemCondition == null || p.ItemCondition == "" || p.ItemCondition == "Not specified"); break;
        }

        // ---- show results
        if (q.FreeReturns) query = query.Where(p => p.FreeReturns);
        if (q.ReturnsAccepted) query = query.Where(p => p.ReturnsAccepted);
        if (q.AuthorizedSeller) query = query.Where(p => p.AuthorizedSeller);
        if (q.Deals) query = query.Where(p => p.ListPrice != null && p.Price != null && p.ListPrice * 0.8m >= p.Price);
        if (q.SaleItems) query = query.Where(p => p.ListPrice != null && p.Price != null && p.ListPrice > p.Price);
        if (q.Lots) query = query.Where(p => p.ListedAsLot);
        if (q.Charity) query = query.Where(p => p.BenefitsCharity);
        if (q.AuthGuarantee) query = query.Where(p => p.AuthenticityGuarantee);
        if (q.EndingEnabled)
        {
            var limit = now.AddHours(q.EndingHours);
            if (q.EndingOp == "more")
                query = query.Where(p => p.IsAuction == true && p.AuctionEndTime > limit);
            else
                query = query.Where(p => p.IsAuction == true && p.AuctionEndTime > now && p.AuctionEndTime <= limit);
        }
        if (q.BidsEnabled)
        {
            query = query.Where(p => p.IsAuction == true);
            if (q.MinBids.HasValue) { var v = q.MinBids.Value; query = query.Where(p => db.Bids.Count(b => b.ProductId == p.Id) >= v); }
            if (q.MaxBids.HasValue) { var v = q.MaxBids.Value; query = query.Where(p => db.Bids.Count(b => b.ProductId == p.Id) <= v); }
        }
        if (q.QtyEnabled)
        {
            if (q.MinQty.HasValue) { var v = q.MinQty.Value; query = query.Where(p => p.Inventories.Sum(i => i.Quantity ?? 0) >= v); }
            if (q.MaxQty.HasValue) { var v = q.MaxQty.Value; query = query.Where(p => p.Inventories.Sum(i => i.Quantity ?? 0) <= v); }
        }

        // ---- shipping / location
        if (q.FreeShipping) query = query.Where(p => p.FreeShipping);
        if (q.LocalPickup) query = query.Where(p => p.LocalPickup);
        switch (q.Location)
        {
            case "us":
                query = query.Where(p => p.ItemCountry == "US"); break;
            case "na":
                query = query.Where(p => p.ItemCountry == "US" || p.ItemCountry == "CA" || p.ItemCountry == "MX"); break;
            case "located" when !string.IsNullOrEmpty(q.LocatedIn):
                {
                    var country = q.LocatedIn!;
                    query = query.Where(p => p.ItemCountry == country); break;
                }
            case "available" when !string.IsNullOrEmpty(q.AvailableTo):
                {
                    var country = q.AvailableTo!;
                    query = query.Where(p => p.ShipsTo == "Worldwide" || ("," + p.ShipsTo + ",").Contains("," + country + ","));
                    break;
                }
        }

        // ---- sellers / stores
        if (q.SellerId.HasValue)
        {
            var sid = q.SellerId.Value;
            query = query.Where(p => p.SellerId == sid);
        }
        if (!string.IsNullOrWhiteSpace(q.Store))
        {
            var store = q.Store.Trim();
            query = query.Where(p => db.Stores.Any(s => s.SellerId == p.SellerId && s.StoreName != null && s.StoreName.Contains(store)));
        }
        var sellers = q.SellersEnabled ? TextHelper.Words(q.Sellers) : new List<string>();
        if (sellers.Count > 0)
        {
            var any = Combine(sellers.Select(s => SellerMatch(db, s)), and: false);
            if (q.SellerMode == "exclude")
                query = query.Where(Expression.Lambda<Func<Product, bool>>(Expression.Not(any.Body), any.Parameters));
            else
                query = query.Where(any);
        }
        return query;
    }

    /// <summary>Search + filter (keywords, category, price, advanced options) + sort + paging.</summary>
    public PagedResult<ProductListItem> Search(ProductListQuery q)
    {
        using var db = NewContext();
        var now = DateTime.UtcNow;
        IQueryable<Product> query = ApplyFilters(db, db.Products.AsNoTracking().Where(p => p.IsActive), q, now);

        var total = query.Count();

        // ThenBy(Id) keeps the order stable between pages
        IOrderedQueryable<Product> ordered = q.SortBy switch
        {
            "price_asc" => query.OrderBy(p => p.Price).ThenBy(p => p.Id),
            "price_desc" => query.OrderByDescending(p => p.Price).ThenBy(p => p.Id),
            "shipprice_asc" => query.OrderBy(p => (p.Price ?? 0m) + (p.ShippingCost ?? 0m)).ThenBy(p => p.Id),
            "shipprice_desc" => query.OrderByDescending(p => (p.Price ?? 0m) + (p.ShippingCost ?? 0m)).ThenBy(p => p.Id),
            "ending" => query.OrderBy(p => p.IsAuction == true && p.AuctionEndTime > now ? 0 : 1).ThenBy(p => p.AuctionEndTime).ThenBy(p => p.Id),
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

    /// <summary>"Explore related items": products of other categories first, then the same category.</summary>
    public List<ProductListItem> GetExplore(int productId, int? categoryId, int take)
    {
        var cid = categoryId ?? 0;
        using var db = NewContext();
        return Project(db, db.Products.AsNoTracking()
            .Where(p => p.IsActive && p.Id != productId)
            .OrderBy(p => p.CategoryId == cid ? 1 : 0)
            .ThenByDescending(p => p.Id)
            .Take(take));
    }

    /// <summary>Stores for "Find stores" (name or description contains the text).</summary>
    public List<StoreItem> SearchStores(string? text, int take)
    {
        using var db = NewContext();
        var query = db.Stores.AsNoTracking().Where(s => s.SellerId != null && s.StoreName != null);
        if (!string.IsNullOrWhiteSpace(text))
        {
            var t = text.Trim();
            query = query.Where(s => s.StoreName!.Contains(t) || (s.Description != null && s.Description.Contains(t)));
        }
        return query.OrderBy(s => s.StoreName).Take(take).Select(s => new StoreItem
        {
            SellerId = s.SellerId!.Value,
            StoreName = s.StoreName!,
            Description = s.Description,
            ItemCount = db.Products.Count(p => p.SellerId == s.SellerId && p.IsActive)
        }).ToList();
    }

    private static Dictionary<string, List<string>> ParseVariants(string? raw)
    {
        if (string.IsNullOrWhiteSpace(raw)) return new();
        try
        {
            var d = JsonSerializer.Deserialize<Dictionary<string, List<string>>>(raw);
            return d == null ? new() : d.Where(kv => kv.Value is { Count: > 0 }).ToDictionary(kv => kv.Key, kv => kv.Value);
        }
        catch (JsonException) { return new(); }
    }

    private static List<KeyValuePair<string, string>> ParseSpecifics(string? raw)
    {
        if (string.IsNullOrWhiteSpace(raw)) return new();
        try
        {
            var d = JsonSerializer.Deserialize<Dictionary<string, string>>(raw);
            return d == null ? new() : d.Where(kv => !string.IsNullOrWhiteSpace(kv.Value)).ToList();
        }
        catch (JsonException) { return new(); }
    }

    /// <summary>Product page: product + seller profile + feedback + coupon. Null when missing or hidden.</summary>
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
                x.Subtitle,
                x.ListPrice,
                x.ItemCondition,
                x.Brand,
                x.ItemSpecifics,
                x.Variants,
                x.ItemLocation,
                x.ItemCountry,
                x.ShipsTo,
                x.ShippingCost,
                x.FreeShipping,
                x.LocalPickup,
                x.ReturnsAccepted,
                x.FreeReturns,
                x.ReturnDays,
                x.AuthorizedSeller,
                x.AuthenticityGuarantee,
                x.BenefitsCharity,
                x.SoldCount,
                x.WatchCount,
                x.CreatedAt,
                BidCount = db.Bids.Count(b => b.ProductId == x.Id),
                AuctionClosed = db.AuctionResults.Any(a => a.ProductId == x.Id),
                Rating = x.Reviews.Average(r => (double?)r.Rating),
                ReviewCount = x.Reviews.Count(),
                Stock = x.Inventories.Sum(i => i.Quantity ?? 0)
            })
            .FirstOrDefault();
        if (p == null) return null;

        // ---- feedback ("This item" + "All items" of the seller)
        var thisRows = db.Reviews.AsNoTracking()
            .Where(r => r.ProductId == id)
            .OrderByDescending(r => r.CreatedAt)
            .Take(reviewTake)
            .Select(r => new { r.Id, r.ReviewerId, Name = r.Reviewer != null ? r.Reviewer.Username : null, r.Rating, r.Comment, r.CreatedAt, r.ProductId })
            .ToList();

        var allRows = new List<(int Id, int? ReviewerId, string? Name, int? Rating, string? Comment, DateTime? CreatedAt, int? ProductId)>();
        var allCount = 0;
        if (p.SellerId.HasValue)
        {
            var sid = p.SellerId.Value;
            var sellerReviews = db.Reviews.AsNoTracking().Where(r => r.Product != null && r.Product.SellerId == sid);
            allCount = sellerReviews.Count();
            allRows = sellerReviews.OrderByDescending(r => r.CreatedAt).Take(reviewTake)
                .Select(r => new { r.Id, r.ReviewerId, Name = r.Reviewer != null ? r.Reviewer.Username : null, r.Rating, r.Comment, r.CreatedAt, r.ProductId })
                .AsEnumerable().Select(r => (r.Id, r.ReviewerId, r.Name, r.Rating, r.Comment, r.CreatedAt, r.ProductId)).ToList();
        }

        var reviewerIds = thisRows.Where(r => r.ReviewerId.HasValue).Select(r => r.ReviewerId!.Value)
            .Concat(allRows.Where(r => r.ReviewerId.HasValue).Select(r => r.ReviewerId!.Value)).Distinct().ToList();
        var scores = reviewerIds.Count == 0 ? new Dictionary<int, int>() : db.Reviews.AsNoTracking()
            .Where(r => r.ReviewerId.HasValue && reviewerIds.Contains(r.ReviewerId.Value))
            .GroupBy(r => r.ReviewerId!.Value)
            .Select(g => new { Id = g.Key, N = g.Count() })
            .ToDictionary(g => g.Id, g => g.N);

        ReviewItem ToItem(int rid, int? reviewerId, string? name, int? rating, string? comment, DateTime? at, int? productId) => new()
        {
            Id = rid,
            ReviewerName = name,
            MaskedName = TextHelper.MaskName(name),
            ReviewerScore = reviewerId.HasValue && scores.TryGetValue(reviewerId.Value, out var n) ? n : 0,
            Rating = rating ?? 0,
            Comment = comment,
            CreatedAt = at,
            ProductId = productId
        };

        var reviews = thisRows.Select(r => ToItem(r.Id, r.ReviewerId, r.Name, r.Rating, r.Comment, r.CreatedAt, r.ProductId)).ToList();
        var allFeedback = allRows.Select(r => ToItem(r.Id, r.ReviewerId, r.Name, r.Rating, r.Comment, r.CreatedAt, r.ProductId)).ToList();

        // ---- seller profile
        var seller = new SellerProfile { UserName = p.SellerName, DisplayName = p.SellerName ?? "Seller" };
        if (p.SellerId.HasValue)
        {
            var sid = p.SellerId.Value;
            seller.Id = sid;
            var store = db.Stores.AsNoTracking().Where(s => s.SellerId == sid)
                .Select(s => new { s.StoreName, s.Description, s.PositiveRate, s.FeedbackCount, s.ItemsSold, s.ShipCostRating, s.ShipSpeedRating, s.CommRating, s.RespondsWithinHours })
                .FirstOrDefault();
            seller.Joined = db.Users.AsNoTracking().Where(u => u.Id == sid).Select(u => u.CreatedAt).FirstOrDefault();

            var sellerReviews = db.Reviews.AsNoTracking().Where(r => r.Product != null && r.Product.SellerId == sid);
            var positive = sellerReviews.Count(r => r.Rating >= 4);
            var avg = sellerReviews.Average(r => (double?)r.Rating);
            var soldBySeller = db.Products.AsNoTracking().Where(x => x.SellerId == sid).Sum(x => (int?)x.SoldCount) ?? 0;

            seller.StoreName = store?.StoreName;
            seller.StoreDescription = store?.Description;
            if (!string.IsNullOrWhiteSpace(store?.StoreName)) seller.DisplayName = store!.StoreName!;
            seller.PositiveRate = store?.PositiveRate ?? (allCount > 0 ? Math.Round(positive * 100m / allCount, 1) : 0m);
            seller.FeedbackCount = store?.FeedbackCount ?? allCount;
            seller.ItemsSold = store?.ItemsSold ?? soldBySeller;
            seller.RespondsWithinHours = store?.RespondsWithinHours;
            seller.AccurateRating = avg.HasValue ? Math.Round((decimal)avg.Value, 1) : 0m;
            seller.ShipCostRating = store?.ShipCostRating ?? seller.AccurateRating;
            seller.ShipSpeedRating = store?.ShipSpeedRating ?? seller.AccurateRating;
            seller.CommRating = store?.CommRating ?? seller.AccurateRating;

            seller.Categories = db.Products.AsNoTracking()
                .Where(x => x.SellerId == sid && x.IsActive && x.Category != null)
                .Select(x => new SellerCategory { Id = x.CategoryId!.Value, Name = x.Category!.Name! })
                .Distinct().OrderBy(c => c.Name).Take(8).ToList();
            seller.OtherItems = Project(db, db.Products.AsNoTracking()
                .Where(x => x.IsActive && x.SellerId == sid && x.Id != id)
                .OrderByDescending(x => x.Id).Take(3));
        }

        // ---- sales figures: stored demo count + real orders
        var soldReal = db.OrderItems.AsNoTracking().Where(oi => oi.ProductId == id).Sum(oi => oi.Quantity ?? 0);
        var since = DateTime.UtcNow.AddHours(-24);
        var soldToday = (from oi in db.OrderItems.AsNoTracking()
                         join o in db.Orders.AsNoTracking() on oi.OrderId equals o.Id
                         where oi.ProductId == id && o.OrderDate >= since
                         select oi.Quantity ?? 0).Sum();

        // ---- one active coupon (shown in the blue "% off with code" box)
        var now = DateTime.UtcNow;
        var coupon = db.Coupons.AsNoTracking()
            .Where(c => c.Code != null && c.DiscountPercent > 0
                        && (c.StartDate == null || c.StartDate <= now) && (c.EndDate == null || c.EndDate >= now)
                        && (c.MaxUsage == null || c.UsedCount < c.MaxUsage)
                        && (c.ProductId == null || c.ProductId == id))
            .OrderByDescending(c => c.DiscountPercent)
            .Select(c => new CouponInfo { Code = c.Code!, Percent = c.DiscountPercent!.Value, EndDate = c.EndDate })
            .FirstOrDefault();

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
            Subtitle = p.Subtitle,
            Description = p.Description,
            Price = p.Price ?? 0m,
            ListPrice = p.ListPrice,
            Images = ImageHelper.Parse(p.Images),
            CategoryId = p.CategoryId,
            CategoryName = p.CategoryName,
            SellerId = p.SellerId,
            SellerName = p.SellerName,
            StoreName = seller.StoreName,
            StoreDescription = seller.StoreDescription,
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
            Reviews = reviews,
            ItemCondition = p.ItemCondition,
            Brand = p.Brand,
            Variants = ParseVariants(p.Variants),
            ItemSpecifics = ParseSpecifics(p.ItemSpecifics),
            ItemLocation = p.ItemLocation,
            ItemCountry = p.ItemCountry,
            ShipsTo = p.ShipsTo,
            ShippingCost = p.ShippingCost,
            FreeShipping = p.FreeShipping,
            LocalPickup = p.LocalPickup,
            ReturnsAccepted = p.ReturnsAccepted,
            FreeReturns = p.FreeReturns,
            ReturnDays = p.ReturnDays,
            AuthorizedSeller = p.AuthorizedSeller,
            AuthenticityGuarantee = p.AuthenticityGuarantee,
            BenefitsCharity = p.BenefitsCharity,
            SoldCount = p.SoldCount + soldReal,
            SoldToday = soldToday,
            WatchCount = p.WatchCount,
            CreatedAt = p.CreatedAt,
            Seller = seller,
            Coupon = coupon,
            AllFeedback = allFeedback,
            AllFeedbackCount = allCount
        };
    }
}
