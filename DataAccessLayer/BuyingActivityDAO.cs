using BusinessObjects.Constants;
using BusinessObjects.DTOs;
using BusinessObjects.Helpers;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer;

// Read-only buyer dashboard. Does not settle auctions, reserve stock or create orders.
public sealed class BuyingActivityDAO
{
    private static readonly Lazy<BuyingActivityDAO> _instance = new(() => new BuyingActivityDAO());
    private BuyingActivityDAO() { }
    public static BuyingActivityDAO Instance => _instance.Value;

    private static DateTime Utc(DateTime value) => DateTime.SpecifyKind(value, DateTimeKind.Utc);

    public BuyingActivityPage? GetPage(int buyerId, string tab, int page)
    {
        using var db = new CloneEbayContext();
        if (buyerId <= 0 || !db.Users.AsNoTracking().Any(u => u.Id == buyerId &&
            u.Role == Roles.Buyer && !u.IsLocked && u.EmailConfirmed)) return null;

        var now = DateTime.UtcNow;
        // Scope to the authenticated buyer BEFORE grouping or paging.
        var myBids = from b in db.Bids.AsNoTracking()
                     join p in db.Products.AsNoTracking() on b.ProductId equals (int?)p.Id
                     where b.BidderId == buyerId && b.BidderId != p.SellerId && p.IsAuction == true &&
                           b.Amount.HasValue && b.Amount > 0 && b.Amount >= p.Price &&
                           b.BidTime.HasValue && b.BidTime < p.AuctionEndTime
                     select b;
        var bidGroups = myBids.GroupBy(b => b.ProductId!.Value)
            .Select(g => new { ProductId = g.Key, LastBid = g.Max(b => b.BidTime) });
        var myOffers = db.Offers.AsNoTracking().Where(o => o.BuyerId == buyerId);
        int bidTotal = bidGroups.Count(), offerTotal = myOffers.Count();
        int total = tab == "offers" ? offerTotal : bidTotal;
        int lastPage = Math.Max(1, (int)Math.Ceiling(total / (double)BuyingActivityPage.PageSize));
        page = Math.Clamp(page, 1, lastPage);
        int skip = (page - 1) * BuyingActivityPage.PageSize;
        var bids = new List<MyBidRow>();
        var offers = new List<MyOfferRow>();

        if (tab == "bids")
        {
            var selected = bidGroups.OrderByDescending(g => g.LastBid).ThenByDescending(g => g.ProductId)
                .Skip(skip).Take(BuyingActivityPage.PageSize).ToList();
            var ids = selected.Select(g => g.ProductId).ToList();
            var products = db.Products.AsNoTracking().Where(p => ids.Contains(p.Id)).ToDictionary(p => p.Id);
            var results = db.AuctionResults.AsNoTracking().Where(a => ids.Contains(a.ProductId)).ToDictionary(a => a.ProductId);
            var stocks = db.Inventories.AsNoTracking().Where(i => i.ProductId.HasValue && ids.Contains(i.ProductId.Value))
                .GroupBy(i => i.ProductId!.Value).Select(g => new { Id = g.Key, Stock = g.Sum(i => i.Quantity ?? 0) })
                .ToDictionary(g => g.Id, g => g.Stock);
            // Other bidders' maxima are used internally ONLY for the public price calculation.
            var allBids = db.Bids.AsNoTracking().Where(b => b.ProductId.HasValue && ids.Contains(b.ProductId.Value))
                .ToList().ToLookup(b => b.ProductId!.Value);
            foreach (var entry in selected)
            {
                if (!products.TryGetValue(entry.ProductId, out var p)) continue;
                var valid = AuctionRules.ValidBids(p.Price ?? 0m, allBids[p.Id].Where(b =>
                    b.BidderId != p.SellerId && b.BidTime.HasValue && b.BidTime < p.AuctionEndTime));
                var own = valid.Where(b => b.BidderId == buyerId).ToList();
                if (own.Count == 0) continue;
                var standing = AuctionRules.Calculate(p.Price ?? 0m, p.ReservePrice, valid);
                results.TryGetValue(p.Id, out var result);
                bool available = p.IsActive && p.IsAuction == true && p.Price.HasValue &&
                    AuctionRules.ValidAmount(p.Price.Value) && stocks.GetValueOrDefault(p.Id) == 1;
                var status = BuyingActivityRules.AuctionStatus(result, buyerId, standing.LeaderId,
                    p.AuctionEndTime, now, available);
                var ownMax = own.Max(b => b.Amount!.Value);
                bool canBid = available && (status == "Winning" || status == "Outbid") &&
                    AuctionRules.Minimum(p.Price ?? 0m, standing, ownMax, standing.LeaderId == buyerId) <= AuctionRules.MaxMoney;
                bids.Add(new MyBidRow(p.Id, p.Title ?? "Untitled item", ImageHelper.First(p.Images),
                    result?.FinalPrice ?? standing.CurrentPrice, ownMax, valid.Count,
                    p.AuctionEndTime.HasValue ? Utc(p.AuctionEndTime.Value) : null, Utc(entry.LastBid!.Value), status,
                    p.IsActive, canBid, BuyingActivityRules.CanCheckoutAuction(result, buyerId, available),
                    status == "OrderCreated"));
            }
        }
        else
        {
            var selected = myOffers.OrderByDescending(o => o.CreatedAt).ThenByDescending(o => o.Id)
                .Skip(skip).Take(BuyingActivityPage.PageSize).ToList();
            var ids = selected.Select(o => o.ProductId).Distinct().ToList();
            var products = db.Products.AsNoTracking().Where(p => ids.Contains(p.Id)).ToDictionary(p => p.Id);
            var stocks = db.Inventories.AsNoTracking().Where(i => i.ProductId.HasValue && ids.Contains(i.ProductId.Value))
                .GroupBy(i => i.ProductId!.Value).Select(g => new { Id = g.Key, Stock = g.Sum(i => i.Quantity ?? 0) })
                .ToDictionary(g => g.Id, g => g.Stock);
            foreach (var o in selected)
            {
                products.TryGetValue(o.ProductId, out var p);
                bool available = p != null && p.IsActive && p.SellerId != buyerId && p.IsAuction != true &&
                    p.BestOfferEnabled && p.Price.HasValue && AuctionRules.ValidAmount(p.Price.Value) &&
                    stocks.GetValueOrDefault(o.ProductId) > 0;
                offers.Add(new MyOfferRow(o.Id, o.ProductId, p?.Title ?? "Unavailable item", ImageHelper.First(p?.Images),
                    p?.Price ?? 0m, o.Amount, o.AcceptedPrice, BuyingActivityRules.OfferStatus(o, now),
                    Utc(o.CreatedAt), Utc(o.ExpiresAt), p?.IsActive == true,
                    OfferRules.CanWithdraw(o.Status, o.ExpiresAt, o.OrderItemId.HasValue, now),
                    BuyingActivityRules.CanCheckoutOffer(o, buyerId, available, now), o.OrderItemId.HasValue));
            }
        }
        return new BuyingActivityPage
        {
            Tab = tab,
            Page = page,
            Total = total,
            BidTotal = bidTotal,
            OfferTotal = offerTotal,
            ServerUtc = now,
            Bids = bids,
            Offers = offers
        };
    }
}
