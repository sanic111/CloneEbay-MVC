using System.Data;
using BusinessObjects.Constants;
using BusinessObjects.DTOs;
using BusinessObjects.Helpers;
using BusinessObjects.Models;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer;

public sealed class BidDAO : BaseDAO<Bid>
{
    private static readonly Lazy<BidDAO> _instance = new(() => new BidDAO());
    private BidDAO() { }
    public static BidDAO Instance => _instance.Value;

    // All auction writes lock the same product row before reading bids/results.
    // Future AuctionBuyItNow and AuctionWon checkout MUST follow this lock order.
    private static Product? LockProduct(CloneEbayContext db, int id) => db.Products
        .FromSqlInterpolated($"SELECT * FROM dbo.[Product] WITH (UPDLOCK, HOLDLOCK) WHERE [id] = {id}")
        .AsTracking().ToList().SingleOrDefault();
    private static bool BuyerAllowed(CloneEbayContext db, int id) => id > 0 && db.Users.Any(u =>
        u.Id == id && u.Role == Roles.Buyer && !u.IsLocked && u.EmailConfirmed);
    private static int Stock(CloneEbayContext db, int id) => db.Inventories.Where(i => i.ProductId == id).Sum(i => i.Quantity ?? 0);
    private static List<Bid> Bids(CloneEbayContext db, Product p) => AuctionRules.ValidBids(p.Price ?? 0m,
        db.Bids.AsNoTracking().Where(b => b.ProductId == p.Id && b.BidderId != p.SellerId &&
            b.BidTime != null && b.BidTime < p.AuctionEndTime).ToList());

    private static T Transaction<T>(Func<CloneEbayContext, T> action)
    {
        using var context = NewContext();
        return context.Database.CreateExecutionStrategy().Execute(() =>
        {
            using var db = NewContext();
            using var tx = db.Database.BeginTransaction(IsolationLevel.Serializable);
            T value = action(db);
            tx.Commit();
            return value;
        });
    }

    private static bool ValidListing(Product? p) => p != null && p.IsActive && p.IsAuction == true &&
        p.Price.HasValue && AuctionRules.ValidAmount(p.Price.Value) && p.AuctionEndTime.HasValue;

    public AuctionSnapshot? GetSnapshot(int productId, int viewerId)
    {
        return Transaction<AuctionSnapshot?>(db =>
        {
            var p = db.Products.AsNoTracking().SingleOrDefault(x => x.Id == productId && x.IsActive && x.IsAuction == true);
            if (p == null) return null;
            var bids = Bids(db, p);
            var standing = AuctionRules.Calculate(p.Price ?? 0m, p.ReservePrice, bids);
            var result = db.AuctionResults.AsNoTracking().SingleOrDefault(a => a.ProductId == productId);
            var now = DateTime.UtcNow;
            var ownMax = viewerId > 0 ? bids.Where(b => b.BidderId == viewerId).Max(b => b.Amount) : null;
            bool leading = viewerId > 0 && standing.LeaderId == viewerId;
            bool open = ValidListing(p) && result == null && p.AuctionEndTime!.Value > now && Stock(db, productId) == 1;
            bool allowed = open && viewerId != p.SellerId && BuyerAllowed(db, viewerId);
            decimal minimum = AuctionRules.Minimum(p.Price ?? 0m, standing, ownMax, leading);
            string status = result?.Outcome ?? (open ? "Open" : p.AuctionEndTime <= now ? "Closing" : "Unavailable");
            string myStatus = result != null
                ? result.Outcome == "Won" && result.WinnerId == viewerId ? "Won" : ownMax.HasValue ? "Lost" : "NotParticipating"
                : ownMax.HasValue ? leading ? "Winning" : "Outbid" : "NotParticipating";
            return new AuctionSnapshot
            {
                ProductId = productId,
                CurrentPrice = result?.FinalPrice ?? standing.CurrentPrice,
                BidCount = bids.Count,
                MyMaximumBid = ownMax,
                MinimumBid = open && minimum <= AuctionRules.MaxMoney ? minimum : null,
                ReserveNotMet = p.ReservePrice.HasValue && !standing.ReserveMet,
                CanBid = allowed && minimum <= AuctionRules.MaxMoney,
                CanBuyNow = open && p.BuyItNowPrice.HasValue && bids.Count == 0,
                Status = status,
                MyStatus = myStatus,
                EndUtc = p.AuctionEndTime.HasValue ? DateTime.SpecifyKind(p.AuctionEndTime.Value, DateTimeKind.Utc) : null,
                ServerUtc = now,
                History = AuctionRules.History(p.Price ?? 0m, p.ReservePrice, bids)
            };
        });
    }

    public BidSubmission PlaceBid(int buyerId, int productId, decimal amount, Guid requestId)
    {
        if (!AuctionRules.ValidAmount(amount) || requestId == Guid.Empty || buyerId <= 0 || productId <= 0)
            return new(false, "Invalid bid request.");
        return Transaction<BidSubmission>(db =>
        {
            var p = LockProduct(db, productId);
            if (!BuyerAllowed(db, buyerId)) return new(false, "Sign in with an active, confirmed buyer account.");
            var previous = db.Bids.AsNoTracking().FirstOrDefault(b => b.RequestId == requestId);
            if (previous != null)
                return previous.BidderId == buyerId && previous.ProductId == productId && previous.Amount == amount
                    ? new(true, "Your bid was already recorded.") : new(false, "Invalid or reused bid request.");
            if (!ValidListing(p) || p!.SellerId == buyerId || p.AuctionEndTime!.Value <= DateTime.UtcNow ||
                db.AuctionResults.Any(a => a.ProductId == productId) || Stock(db, productId) != 1)
                return new(false, "This auction is not available for bidding.");
            var bids = Bids(db, p);
            var standing = AuctionRules.Calculate(p.Price!.Value, p.ReservePrice, bids);
            var ownMax = bids.Where(b => b.BidderId == buyerId).Max(b => b.Amount);
            decimal minimum = AuctionRules.Minimum(p.Price.Value, standing, ownMax, standing.LeaderId == buyerId);
            if (amount < minimum) return new(false, $"Enter a maximum bid of US ${minimum:F2} or more.");
            var now = DateTime.UtcNow;
            // SQL datetime rounds to ~3ms; avoid a rounded timestamp at/after the deadline.
            if (now.AddMilliseconds(4) >= p.AuctionEndTime.Value) return new(false, "This auction has ended.");
            db.Bids.Add(new Bid { ProductId = productId, BidderId = buyerId, Amount = amount, BidTime = now, RequestId = requestId });
            db.SaveChanges();
            return new(true, "Your maximum bid has been recorded.");
        });
    }

    public List<int> GetDueAuctions(int limit)
    {
        using var db = NewContext();
        var now = DateTime.UtcNow;
        return db.Products.AsNoTracking().Where(p => p.IsActive && p.IsAuction == true && p.AuctionEndTime.HasValue &&
            p.AuctionEndTime <= now && !db.AuctionResults.Any(a => a.ProductId == p.Id))
            .OrderBy(p => p.AuctionEndTime).ThenBy(p => p.Id).Take(limit).Select(p => p.Id).ToList();
    }

    public void CloseIfDue(int productId) => Transaction(db =>
    {
        var p = LockProduct(db, productId);
        var now = DateTime.UtcNow;
        if (p == null || !p.IsActive || p.IsAuction != true || !p.AuctionEndTime.HasValue || p.AuctionEndTime > now ||
            db.AuctionResults.Any(a => a.ProductId == productId)) return false;
        var standing = AuctionRules.Calculate(p.Price ?? 0m, p.ReservePrice, Bids(db, p));
        bool won = ValidListing(p) && Stock(db, productId) == 1 && standing.LeaderId.HasValue && standing.ReserveMet;
        db.AuctionResults.Add(new AuctionResult
        {
            ProductId = productId,
            WinnerId = won ? standing.LeaderId : null,
            FinalPrice = won ? standing.CurrentPrice : null,
            Outcome = won ? "Won" : "NoSale",
            ClosedAt = now
        });
        db.SaveChanges();
        return true;
    });
}
