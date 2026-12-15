using System.Data;
using BusinessObjects.Constants;
using BusinessObjects.DTOs;
using BusinessObjects.Helpers;
using BusinessObjects.Models;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer;

public sealed class OfferDAO : BaseDAO<Offer>
{
    private static readonly Lazy<OfferDAO> _instance = new(() => new OfferDAO());
    private OfferDAO() { }
    public static OfferDAO Instance => _instance.Value;

    private static T Transaction<T>(Func<CloneEbayContext, T> action)
    {
        using var context = NewContext();
        return context.Database.CreateExecutionStrategy().Execute(() =>
        {
            using var db = NewContext();
            using var tx = db.Database.BeginTransaction(IsolationLevel.Serializable);
            var value = action(db);
            tx.Commit();
            return value;
        });
    }
    // Match BidDAO's product-first lock order. Phase 6 must acquire this lock before consuming an offer.
    private static Product? LockProduct(CloneEbayContext db, int productId) => db.Products
        .FromSqlInterpolated($"SELECT * FROM dbo.[Product] WITH (UPDLOCK, HOLDLOCK) WHERE [id] = {productId}")
        .AsTracking().ToList().SingleOrDefault();
    private static bool BuyerAllowed(CloneEbayContext db, int buyerId) => buyerId > 0 && db.Users.Any(u =>
        u.Id == buyerId && u.Role == Roles.Buyer && !u.IsLocked && u.EmailConfirmed);
    private static bool Available(CloneEbayContext db, Product? p) => p != null && p.IsActive && p.IsAuction != true &&
        p.BestOfferEnabled && p.Price.HasValue && AuctionRules.ValidAmount(p.Price.Value) &&
        db.Inventories.Where(i => i.ProductId == p.Id).Sum(i => i.Quantity ?? 0) > 0;

    private static void ExpireDue(CloneEbayContext db, int productId, DateTime now)
    {
        var due = db.Offers.Where(o => o.ProductId == productId && o.OrderItemId == null && o.ExpiresAt <= now &&
            (o.Status == OfferRules.Pending || o.Status == OfferRules.Accepted)).ToList();
        foreach (var o in due) o.Status = OfferRules.Expired;
        // AcceptedPrice is retained for an expired acceptance, as permitted by SQL 05.
        if (due.Count > 0) db.SaveChanges();
    }

    public OfferSnapshot? GetSnapshot(int buyerId, int productId) => Transaction<OfferSnapshot?>(db =>
    {
        var p = LockProduct(db, productId);
        if (p == null || !BuyerAllowed(db, buyerId)) return null;
        var now = DateTime.UtcNow;
        ExpireDue(db, productId, now);
        var own = db.Offers.AsNoTracking().Where(o => o.ProductId == productId && o.BuyerId == buyerId)
            .OrderByDescending(o => o.CreatedAt).ThenByDescending(o => o.Id).ToList();
        if (!p.BestOfferEnabled && own.Count == 0) return null;
        bool available = Available(db, p) && p.SellerId != buyerId;
        int remaining = Math.Max(0, OfferRules.MaxAttempts - own.Count);
        bool active = own.Any(o => OfferRules.IsActive(o.Status, o.ExpiresAt, o.OrderItemId.HasValue, now));
        return new OfferSnapshot
        {
            ProductId = productId,
            ListedPrice = p.Price ?? 0m,
            Available = available,
            ServerUtc = now,
            AttemptsRemaining = remaining,
            CanSubmit = available && remaining > 0 && !active,
            Offers = own.Select(o => new OfferEntry(o.Id, o.Amount, o.Status, o.AcceptedPrice,
                DateTime.SpecifyKind(o.CreatedAt, DateTimeKind.Utc), DateTime.SpecifyKind(o.ExpiresAt, DateTimeKind.Utc),
                o.OrderItemId.HasValue, OfferRules.CanWithdraw(o.Status, o.ExpiresAt, o.OrderItemId.HasValue, now),
                available && o.Status == OfferRules.Accepted && o.AcceptedPrice.HasValue && !o.OrderItemId.HasValue && o.ExpiresAt > now)).ToList()
        };
    });

    public OfferSubmission Submit(int buyerId, int productId, decimal amount, Guid requestId)
    {
        if (buyerId <= 0 || productId <= 0 || requestId == Guid.Empty || !AuctionRules.ValidAmount(amount))
            return new(false, "Invalid offer request.");
        return Transaction<OfferSubmission>(db =>
        {
            var p = LockProduct(db, productId);
            if (!BuyerAllowed(db, buyerId)) return new(false, "Sign in with an active, confirmed buyer account.");
            if (p == null) return new(false, "Item not found.");
            var now = DateTime.UtcNow;
            ExpireDue(db, productId, now);
            var previous = db.Offers.AsNoTracking().SingleOrDefault(o => o.RequestId == requestId);
            if (previous != null)
                return previous.BuyerId == buyerId && previous.ProductId == productId && previous.Amount == amount
                    ? new(true, "Your offer was already recorded.", previous.Status) : new(false, "Invalid or reused offer request.");
            if (!Available(db, p) || p.SellerId == buyerId) return new(false, "This item is not available for offers.");
            if (!OfferRules.ValidAmount(amount, p.Price!.Value)) return new(false, "Enter a positive offer below the listed price, with at most two decimal places.");
            var own = db.Offers.Where(o => o.ProductId == productId && o.BuyerId == buyerId).ToList();
            if (own.Count >= OfferRules.MaxAttempts) return new(false, "You have used all your offers for this item.");
            if (own.Any(o => OfferRules.IsActive(o.Status, o.ExpiresAt, o.OrderItemId.HasValue, now)))
                return new(false, "Review your existing active offer first.");
            var status = OfferRules.Decide(amount, p.AutoAcceptPrice, p.AutoDeclinePrice);
            db.Offers.Add(new Offer
            {
                ProductId = productId,
                BuyerId = buyerId,
                Amount = amount,
                RequestId = requestId,
                Status = status,
                CreatedAt = now,
                ExpiresAt = OfferRules.Deadline(now, status),
                AcceptedPrice = status == OfferRules.Accepted ? amount : null
            });
            // Acceptance is not a stock reservation. Phase 6 rechecks stock and consumes the offer atomically.
            db.SaveChanges();
            return new(true, status switch
            {
                OfferRules.Accepted => "Your offer was accepted! Review your accepted price.",
                OfferRules.Declined => "Your offer was declined. You may make another offer if attempts remain.",
                _ => "Your offer is pending a seller response."
            }, status);
        });
    }

    public OfferSubmission Withdraw(int buyerId, int productId, int offerId) => Transaction<OfferSubmission>(db =>
    {
        if (LockProduct(db, productId) == null || !BuyerAllowed(db, buyerId)) return new(false, "Offer unavailable.");
        var now = DateTime.UtcNow;
        ExpireDue(db, productId, now);
        var offer = db.Offers.SingleOrDefault(o => o.Id == offerId && o.ProductId == productId && o.BuyerId == buyerId);
        if (offer == null) return new(false, "Offer unavailable.");
        if (offer.Status == OfferRules.Withdrawn) return new(true, "Offer already withdrawn.", offer.Status);
        if (!OfferRules.CanWithdraw(offer.Status, offer.ExpiresAt, offer.OrderItemId.HasValue, now))
            return new(false, "Only an active pending offer can be withdrawn.");
        offer.Status = OfferRules.Withdrawn;
        db.SaveChanges();
        return new(true, "Your offer was withdrawn.", offer.Status);
    });

    public List<int> GetDueProducts(int limit)
    {
        using var db = NewContext();
        var now = DateTime.UtcNow;
        return db.Offers.AsNoTracking().Where(o => o.OrderItemId == null && o.ExpiresAt <= now &&
            (o.Status == OfferRules.Pending || o.Status == OfferRules.Accepted))
            .Select(o => o.ProductId).Distinct().OrderBy(id => id).Take(limit).ToList();
    }
    public void ExpireProduct(int productId) => Transaction(db =>
    {
        if (LockProduct(db, productId) == null) return false;
        ExpireDue(db, productId, DateTime.UtcNow);
        return true;
    });
}
