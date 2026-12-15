using BusinessObjects.DTOs;
using BusinessObjects.Helpers;
using BusinessObjects.Models;
using Repositories;
using Services;
using Services.Integration;
using Xunit;

namespace CloneEbay.Tests;

public class Member5ServiceTests
{
    private sealed class FakeReviewRepository : IReviewRepository
    {
        public List<Review> Reviews { get; } = new();
        public HashSet<(int BuyerId, int ProductId)> DeliveredPurchases { get; } = new();
        public Dictionary<int, string> ProductTitles { get; } = new();
        private int _nextId = 1;

        public List<Review> GetByReviewer(int reviewerId) => Reviews.Where(r => r.ReviewerId == reviewerId).ToList();
        public List<BuyerReviewDto> GetDetailsByReviewer(int reviewerId) =>
            Reviews.Where(r => r.ReviewerId == reviewerId).Select(r => new BuyerReviewDto
            {
                Id = r.Id,
                ProductId = r.ProductId ?? 0,
                ProductTitle = GetProductTitle(r.ProductId ?? 0) ?? "Item",
                Rating = r.Rating ?? 0,
                Comment = r.Comment,
                CreatedAt = r.CreatedAt
            }).ToList();

        public bool HasReviewed(int reviewerId, int productId) =>
            Reviews.Any(r => r.ReviewerId == reviewerId && r.ProductId == productId);

        public bool HasDeliveredPurchase(int reviewerId, int productId) =>
            DeliveredPurchases.Contains((reviewerId, productId));

        public List<ReviewableItemDto> GetReviewableItems(int reviewerId) =>
            DeliveredPurchases
                .Where(x => x.BuyerId == reviewerId && !HasReviewed(reviewerId, x.ProductId))
                .Select(x => new ReviewableItemDto
                {
                    OrderId = 1,
                    ProductId = x.ProductId,
                    ProductTitle = GetProductTitle(x.ProductId) ?? $"Product #{x.ProductId}",
                    UnitPrice = 25m
                }).ToList();

        public string? GetProductTitle(int productId) =>
            ProductTitles.TryGetValue(productId, out var title) ? title : null;

        public bool DeleteForReviewer(int reviewId, int reviewerId) =>
            Reviews.RemoveAll(r => r.Id == reviewId && r.ReviewerId == reviewerId) > 0;

        public List<Review> GetAll() => Reviews.ToList();
        public Review? GetById(int id) => Reviews.FirstOrDefault(r => r.Id == id);
        public Review Add(Review entity) { if (entity.Id == 0) entity.Id = _nextId++; Reviews.Add(entity); return entity; }
        public bool Update(Review entity) => true;
        public bool Delete(int id) => Reviews.RemoveAll(r => r.Id == id) > 0;
    }

    private sealed class FakeCouponRepository : ICouponRepository
    {
        public List<Coupon> Coupons { get; } = new();
        public Dictionary<int, string> ProductTitles { get; } = new();
        private int _nextId = 1;

        public Coupon? GetByCode(string code)
        {
            var normalized = CouponRules.Normalize(code);
            return Coupons.FirstOrDefault(c => string.Equals(c.Code, normalized, StringComparison.OrdinalIgnoreCase));
        }

        public List<CouponSummaryDto> GetActiveSummaries(DateTime nowUtc) =>
            Coupons
                .Where(c => CouponRules.ValidateCoupon(c, nowUtc).Success)
                .Select(c => new CouponSummaryDto
                {
                    Id = c.Id,
                    Code = c.Code ?? "",
                    DiscountPercent = c.DiscountPercent ?? 0m,
                    StartDate = c.StartDate,
                    EndDate = c.EndDate,
                    MaxUsage = c.MaxUsage,
                    UsedCount = c.UsedCount,
                    ProductId = c.ProductId,
                    ProductTitle = c.ProductId.HasValue ? GetProductTitle(c.ProductId.Value) : null,
                    IsActiveNow = true
                }).ToList();

        public string? GetProductTitle(int productId) =>
            ProductTitles.TryGetValue(productId, out var title) ? title : null;

        public List<Coupon> GetAll() => Coupons.ToList();
        public Coupon? GetById(int id) => Coupons.FirstOrDefault(c => c.Id == id);
        public Coupon Add(Coupon entity) { if (entity.Id == 0) entity.Id = _nextId++; Coupons.Add(entity); return entity; }
        public bool Update(Coupon entity) => true;
        public bool Delete(int id) => Coupons.RemoveAll(c => c.Id == id) > 0;
    }

    private sealed class FakeNotificationRepository : INotificationRepository
    {
        public List<Notification> Notifications { get; } = new();
        private int _nextId = 1;

        public List<Notification> GetByUser(int userId, string? type = null, bool unreadOnly = false, int take = 100)
        {
            IEnumerable<Notification> q = Notifications.Where(n => n.UserId == userId);
            if (!string.IsNullOrWhiteSpace(type))
                q = q.Where(n => string.Equals(n.Type, type, StringComparison.OrdinalIgnoreCase));
            if (unreadOnly)
                q = q.Where(n => !n.IsRead);
            return q.OrderByDescending(n => n.CreatedAt).ThenByDescending(n => n.Id).Take(take).ToList();
        }

        public int GetUnreadCount(int userId) => Notifications.Count(n => n.UserId == userId && !n.IsRead);

        public bool MarkAsRead(int userId, int notificationId)
        {
            var n = Notifications.FirstOrDefault(x => x.Id == notificationId && x.UserId == userId);
            if (n == null) return false;
            n.IsRead = true;
            return true;
        }

        public int MarkAllAsRead(int userId)
        {
            var unread = Notifications.Where(n => n.UserId == userId && !n.IsRead).ToList();
            foreach (var n in unread) n.IsRead = true;
            return unread.Count;
        }

        public bool ExistsByTitle(int userId, string type, string title) =>
            Notifications.Any(n => n.UserId == userId && n.Type == type && n.Title == title);

        public List<Notification> GetAll() => Notifications.ToList();
        public Notification? GetById(int id) => Notifications.FirstOrDefault(n => n.Id == id);
        public Notification Add(Notification entity) { if (entity.Id == 0) entity.Id = _nextId++; Notifications.Add(entity); return entity; }
        public bool Update(Notification entity) => true;
        public bool Delete(int id) => Notifications.RemoveAll(n => n.Id == id) > 0;
    }

    // ---------------- Reviews ----------------

    [Fact]
    public void Review_Create_RequiresDeliveredOrderAndPreventsDuplicates()
    {
        var reviews = new FakeReviewRepository();
        var notifications = new FakeNotificationRepository();
        var notifSvc = new NotificationService(notifications);
        var svc = new ReviewService(reviews, notifSvc);

        reviews.ProductTitles[10] = "Wireless Headphones";

        // Not delivered yet
        Assert.False(svc.Create(1, 10, 5, "Great!").Success);

        // Delivered -> invalid rating rejected
        reviews.DeliveredPurchases.Add((1, 10));
        Assert.False(svc.Create(1, 10, 0, "Bad rating").Success);
        Assert.False(svc.Create(1, 10, 6, "Bad rating").Success);
        Assert.False(svc.Create(1, 10, 5, new string('a', 1001)).Success);

        // Valid submission
        var ok = svc.Create(1, 10, 5, "  Excellent sound quality!  ");
        Assert.True(ok.Success);
        Assert.Single(reviews.Reviews);
        Assert.Equal("Excellent sound quality!", reviews.Reviews[0].Comment);
        Assert.Single(notifications.Notifications);
        Assert.Equal(NotificationTypes.Feedback, notifications.Notifications[0].Type);

        // Duplicate blocked
        Assert.False(svc.Create(1, 10, 4, "Second try").Success);
        Assert.False(svc.CanReview(1, 10));
    }

    [Fact]
    public void Review_Delete_OnlyAllowsOwner()
    {
        var reviews = new FakeReviewRepository();
        reviews.Add(new Review { Id = 7, ProductId = 10, ReviewerId = 1, Rating = 4, Comment = "Nice" });
        var svc = new ReviewService(reviews);

        Assert.False(svc.Delete(2, 7).Success);
        Assert.True(svc.Delete(1, 7).Success);
        Assert.Empty(reviews.Reviews);
    }

    // ---------------- Coupons ----------------

    [Fact]
    public void Coupon_Validate_EnforcesDatesUsageAndProductScope()
    {
        var repo = new FakeCouponRepository();
        var now = DateTime.UtcNow;
        repo.Add(new Coupon { Code = "WELCOME10", DiscountPercent = 10m, StartDate = now.AddDays(-1), EndDate = now.AddDays(10), MaxUsage = 5, UsedCount = 2 });
        repo.Add(new Coupon { Code = "EXPIRED", DiscountPercent = 15m, StartDate = now.AddDays(-10), EndDate = now.AddDays(-1), MaxUsage = 5, UsedCount = 0 });
        repo.Add(new Coupon { Code = "FUTURE", DiscountPercent = 15m, StartDate = now.AddDays(2), EndDate = now.AddDays(10), MaxUsage = 5, UsedCount = 0 });
        repo.Add(new Coupon { Code = "MAXED", DiscountPercent = 15m, StartDate = now.AddDays(-1), EndDate = now.AddDays(10), MaxUsage = 3, UsedCount = 3 });
        repo.Add(new Coupon { Code = "ONLY99", DiscountPercent = 25m, StartDate = now.AddDays(-1), EndDate = now.AddDays(10), ProductId = 99 });

        var svc = new CouponService(repo);

        Assert.True(svc.Validate(" welcome10 ", null).Success);
        Assert.False(svc.Validate("MISSING", null).Success);
        Assert.False(svc.Validate("EXPIRED", null).Success);
        Assert.False(svc.Validate("FUTURE", null).Success);
        Assert.False(svc.Validate("MAXED", null).Success);
        Assert.False(svc.Validate("ONLY99", 50).Success);
        Assert.True(svc.Validate("ONLY99", 99).Success);
    }

    [Fact]
    public void Coupon_PreviewForLines_ComputesDiscountOnEligibleItemsOnly()
    {
        var repo = new FakeCouponRepository();
        var now = DateTime.UtcNow;
        repo.Add(new Coupon { Code = "ALL20", DiscountPercent = 20m, StartDate = now.AddDays(-1), EndDate = now.AddDays(10), MaxUsage = 50, UsedCount = 0 });
        repo.Add(new Coupon { Code = "ITEM2", DiscountPercent = 50m, StartDate = now.AddDays(-1), EndDate = now.AddDays(10), ProductId = 2 });
        var svc = new CouponService(repo);

        var lines = new List<CartLine>
        {
            new() { ProductId = 1, Quantity = 1, UnitPrice = 100m, Available = true },
            new() { ProductId = 2, Quantity = 2, UnitPrice = 25m, Available = true }
        };

        // Sitewide 20% off $150 = $30 -> final $120
        var sitewide = svc.PreviewForLines("all20", lines);
        Assert.True(sitewide.Success);
        Assert.Equal(150m, sitewide.Data!.Subtotal);
        Assert.Equal(30m, sitewide.Data.DiscountAmount);
        Assert.Equal(120m, sitewide.Data.FinalTotal);

        // Product-specific 50% off Product #2 ($50) = $25 -> final $125
        var scoped = svc.PreviewForLines("ITEM2", lines);
        Assert.True(scoped.Success);
        Assert.Equal(150m, scoped.Data!.Subtotal);
        Assert.Equal(25m, scoped.Data.DiscountAmount);
        Assert.Equal(125m, scoped.Data.FinalTotal);

        // Product-specific coupon rejected if item isn't in checkout
        var missing = svc.PreviewForLines("ITEM2", new List<CartLine> { lines[0] });
        Assert.False(missing.Success);
    }

    // ---------------- Notifications ----------------

    [Fact]
    public void Notification_FiltersDeduplicatesAndMarksReadForOwnerOnly()
    {
        var repo = new FakeNotificationRepository();
        var coupons = new FakeCouponRepository();
        var now = DateTime.UtcNow;
        coupons.Add(new Coupon { Code = "WELCOME10", DiscountPercent = 10m, StartDate = now.AddDays(-1), EndDate = now.AddDays(30), MaxUsage = 100, UsedCount = 0 });

        var svc = new NotificationService(repo, coupons);

        svc.PushOnce(1, NotificationTypes.Order, "Order #10 placed", "Pending payment");
        svc.PushOnce(1, NotificationTypes.Order, "Order #10 placed", "Duplicate retry ignored");
        svc.Push(1, NotificationTypes.Feedback, "Review published", "5 stars");
        svc.SyncPromotions(1);
        svc.SyncPromotions(1); // idempotent

        Assert.Equal(3, svc.GetByUser(1).Count);
        Assert.Equal(3, svc.GetUnreadCount(1));
        Assert.Single(svc.GetByUser(1, NotificationTypes.Order));
        Assert.Single(svc.GetByUser(1, NotificationTypes.Promotion));
        Assert.Single(svc.GetByUser(1, NotificationTypes.Feedback));

        var firstId = svc.GetByUser(1).First().Id;
        Assert.False(svc.MarkAsRead(99, firstId).Success);
        Assert.True(svc.MarkAsRead(1, firstId).Success);
        Assert.Equal(2, svc.GetUnreadCount(1));
        Assert.Equal(2, svc.GetByUser(1, null, unreadOnly: true).Count);

        Assert.True(svc.MarkAllAsRead(1).Success);
        Assert.Equal(0, svc.GetUnreadCount(1));
    }

    [Fact]
    public void OrderAndPayment_ConfirmDeliveryAndPaymentPushOrderNotifications()
    {
        var orders = new FakeOrderRepository();
        var payments = new FakePaymentRepository();
        var shipping = new FakeShippingInfoRepository();
        var notifications = new FakeNotificationRepository();
        var notifSvc = new NotificationService(notifications);

        orders.Add(new Order { Id = 55, BuyerId = 1, TotalPrice = 100m, DiscountAmount = 10m, CouponCode = "WELCOME10", Status = "Pending" });

        var paySvc = new PaymentService(
            payments,
            orders,
            shipping,
            new IPaymentGateway[] { new SimulatedPayPalGateway(), new CashOnDeliveryGateway() },
            notificationService: notifSvc);

        var payResult = paySvc.Pay(55, 1, "PayPal");
        Assert.True(payResult.Success);
        Assert.Equal(90m, payResult.Data!.Amount);
        Assert.Single(notifications.Notifications);
        Assert.Contains("Order #55", notifications.Notifications[0].Title);

        var orderSvc = new OrderService(
            orders,
            new FakeOrderItemRepository(),
            new FakeAddressService(),
            notificationService: notifSvc);

        var delivered = orderSvc.ConfirmDelivery(1, 55);
        Assert.True(delivered.Success);
        Assert.Equal("Delivered", orders.GetById(55)!.Status);
        Assert.Equal(2, notifications.Notifications.Count);
        Assert.Contains("delivered", notifications.Notifications[1].Title, StringComparison.OrdinalIgnoreCase);
    }
}
