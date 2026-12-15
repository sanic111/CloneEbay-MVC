using BusinessObjects.Helpers;
using BusinessObjects.Constants;
using System.Data;
using BusinessObjects.DTOs;
using BusinessObjects.Models;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer;

public sealed class OrderDAO : BaseDAO<Order>
{
    private static readonly Lazy<OrderDAO> _instance = new(() => new OrderDAO());
    private OrderDAO() { }
    public static OrderDAO Instance => _instance.Value;

    private static Product? LockProduct(CloneEbayContext db, int id) => db.Products
        .FromSqlInterpolated($"SELECT * FROM dbo.[Product] WITH (UPDLOCK, HOLDLOCK) WHERE [id] = {id}")
        .AsTracking().ToList().SingleOrDefault();
    private static bool BuyerAllowed(CloneEbayContext db, int id) => db.Users.Any(u =>
        u.Id == id && u.Role == Roles.Buyer && !u.IsLocked && u.EmailConfirmed);

    private static decimal? SpecialPrice(CloneEbayContext db, Product product, string type, int buyerId,
        int? offerId, int stock, out AuctionResult? result, out Offer? offer)
    {
        result = null; offer = null;
        bool hasValidBids = false;
        if (type is PurchaseRules.AuctionBuyItNow or PurchaseRules.AuctionWon)
        {
            result = db.AuctionResults.SingleOrDefault(a => a.ProductId == product.Id);
            if (type == PurchaseRules.AuctionBuyItNow)
                hasValidBids = AuctionRules.ValidBids(product.Price ?? 0m, db.Bids.AsNoTracking()
                    .Where(b => b.ProductId == product.Id && b.BidderId != product.SellerId && b.BidTime != null && b.BidTime < product.AuctionEndTime).ToList()).Count > 0;
        }
        else if (type == PurchaseRules.BestOffer)
            offer = db.Offers.SingleOrDefault(o => o.Id == offerId && o.ProductId == product.Id && o.BuyerId == buyerId);
        return PurchaseRules.ResolveSpecialPrice(product, type, buyerId, stock, hasValidBids, result, offer, DateTime.UtcNow);
    }

    public CartLine? QuoteSpecial(int buyerId, int productId, string purchaseType, int? offerId)
    {
        if (!PurchaseRules.IsSpecial(purchaseType) || !PurchaseRules.ValidSource(purchaseType, offerId)) return null;
        using var context = NewContext();
        return context.Database.CreateExecutionStrategy().Execute<CartLine?>(() =>
        {
            using var db = NewContext();
            using var tx = db.Database.BeginTransaction(IsolationLevel.Serializable);
            var p = LockProduct(db, productId);
            if (p == null || !BuyerAllowed(db, buyerId)) return null;
            var stock = db.Inventories.Where(i => i.ProductId == productId).Sum(i => i.Quantity ?? 0);
            var price = SpecialPrice(db, p, purchaseType, buyerId, offerId, stock, out _, out _);
            if (!price.HasValue) return null;
            var seller = db.Users.Where(u => u.Id == p.SellerId).Select(u => u.Username).FirstOrDefault();
            var line = new CartLine
            {
                ProductId = p.Id,
                Quantity = 1,
                Title = p.Title ?? "Item",
                ImageUrl = ImageHelper.First(p.Images),
                SellerId = p.SellerId,
                SellerName = seller ?? "Seller",
                Stock = stock,
                UnitPrice = price.Value,
                Available = true
            };
            tx.Commit(); return line;
        });
    }

    // All writes share one DbContext and serializable transaction. A retry uses the same request ID.
    // Pending orders reserve stock; payment/cancellation must later finalize or release that reservation.
    public (Order? Order, string Error) CreatePending(int? buyerId, PlaceOrderRequest request, bool useCurrentCart = false)
    {
        bool special = PurchaseRules.IsSpecial(request.PurchaseType);
        if (!PurchaseRules.ValidSource(request.PurchaseType, request.OfferId) ||
            (special && (useCurrentCart || !buyerId.HasValue || !request.Direct || request.Items == null || request.Items.Count != 1 || request.Items[0] == null || request.Items[0].Quantity != 1)))
            return (null, "Invalid purchase source.");
        using var context = NewContext();
        return context.Database.CreateExecutionStrategy().Execute<(Order? Order, string Error)>(() =>
        {
            using var db = NewContext();
            using var tx = db.Database.BeginTransaction(IsolationLevel.Serializable);
            // Acquire the same product lock as bidding/offer expiry before checking the special purchase.
            var specialProduct = special ? LockProduct(db, request.Items[0].ProductId) : null;
            var previous = db.Orders.AsNoTracking().FirstOrDefault(o => o.CheckoutRequestId == request.RequestId);
            if (previous != null)
                return previous.BuyerId == buyerId && (buyerId.HasValue || string.Equals(previous.GuestEmail, request.GuestEmail, StringComparison.OrdinalIgnoreCase))
                    ? (previous, "") : (null, "Invalid checkout request.");

            Address? source;
            if (buyerId.HasValue)
            {
                if (special ? !BuyerAllowed(db, buyerId.Value) : !db.Users.Any(u => u.Id == buyerId.Value))
                    return (null, "Buyer account not found or unavailable.");
                source = db.Addresses.AsNoTracking().FirstOrDefault(a => a.Id == request.AddressId && a.UserId == buyerId.Value);
            }
            else source = request.GuestAddress;
            if (source == null || string.IsNullOrWhiteSpace(source.FullName) || string.IsNullOrWhiteSpace(source.Street)
                || string.IsNullOrWhiteSpace(source.City) || string.IsNullOrWhiteSpace(source.Country) || string.IsNullOrWhiteSpace(source.Phone))
                return (null, "Choose a valid shipping address.");

            var cart = !request.Direct && buyerId.HasValue
                ? db.CartItems.Where(c => c.UserId == buyerId.Value).ToList() : new List<CartItem>();
            var items = useCurrentCart ? cart.Select(c => new CheckoutLineInput { ProductId = c.ProductId, Quantity = c.Quantity }).ToList() : request.Items;
            if (items == null || items.Count == 0 || items.Count > 100 || items.Any(i => i == null || i.ProductId <= 0 || i.Quantity <= 0)
                || items.Select(i => i.ProductId).Distinct().Count() != items.Count || (request.Direct && items.Count != 1))
                return (null, "Your checkout items are invalid or empty.");
            // Reject stale server cart reviews instead of silently buying items added in another tab.
            if (!request.Direct && buyerId.HasValue && (cart.Count != items.Count || cart.Any(c => !items.Any(i => i.ProductId == c.ProductId && i.Quantity == c.Quantity))))
                return (null, "Your cart changed. Refresh checkout and review your items again.");

            decimal total = 0;
            var orderItems = new List<OrderItem>();
            var emailItems = new List<OrderEmailLine>();
            AuctionResult? auctionResult = null;
            Offer? acceptedOffer = null;
            foreach (var item in items.OrderBy(i => i.ProductId))
            {
                var product = special ? specialProduct : LockProduct(db, item.ProductId);
                if (product == null || !product.IsActive || (buyerId.HasValue && product.SellerId == buyerId))
                    return (null, "An item is no longer available.");
                var inventory = db.Inventories.Where(i => i.ProductId == item.ProductId).OrderBy(i => i.Id).ToList();
                decimal? verified = special
                    ? SpecialPrice(db, product, request.PurchaseType, buyerId!.Value, request.OfferId,
                        (int)Math.Min(int.MaxValue, inventory.Sum(i => (long)(i.Quantity ?? 0))), out auctionResult, out acceptedOffer)
                    : product.IsAuction != true ? product.Price : null;
                if (!verified.HasValue || !AuctionRules.ValidAmount(verified.Value))
                    return (null, "This purchase is no longer available. Review the listing or your Bids / Offers.");
                var price = verified.Value;
                if (!buyerId.HasValue && price >= 5000m) return (null, "Please sign in to purchase items priced at $5,000 or more.");
                if (!useCurrentCart && price != item.UnitPrice) return (null, "An item price changed. Refresh checkout and review the new price.");
                if (inventory.Any(i => (i.Quantity ?? 0) < 0) || inventory.Sum(i => (long)(i.Quantity ?? 0)) < item.Quantity)
                    return (null, "An item no longer has enough stock.");
                var remaining = item.Quantity;
                foreach (var row in inventory)
                {
                    int take = Math.Min(remaining, row.Quantity ?? 0);
                    if (take > 0) { row.Quantity = (row.Quantity ?? 0) - take; row.LastUpdated = DateTime.UtcNow; remaining -= take; }
                    if (remaining == 0) break;
                }
                total += price * item.Quantity;
                if (total > 99999999.99m) return (null, "Order total exceeds the supported limit.");
                orderItems.Add(new OrderItem { ProductId = product.Id, Quantity = item.Quantity, UnitPrice = price, PurchaseType = request.PurchaseType });
                emailItems.Add(new OrderEmailLine
                {
                    Title = product.Title ?? "Item",
                    Quantity = item.Quantity,
                    UnitPrice = price,
                    PurchaseType = request.PurchaseType
                });
            }
            decimal discountAmount = 0m;
            string? appliedCouponCode = null;
            if (!string.IsNullOrWhiteSpace(request.CouponCode))
            {
                var normalizedCode = CouponRules.Normalize(request.CouponCode);
                var coupon = db.Coupons
                    .FromSqlInterpolated($"SELECT * FROM dbo.[Coupon] WITH (UPDLOCK, HOLDLOCK) WHERE UPPER([code]) = {normalizedCode}")
                    .AsTracking()
                    .ToList()
                    .SingleOrDefault();

                var (validCoupon, couponError) = CouponRules.ValidateCoupon(coupon, DateTime.UtcNow);
                if (!validCoupon || coupon == null)
                    return (null, couponError);

                var calc = CouponRules.CalculateDiscount(
                    coupon,
                    orderItems.Select(i => (i.ProductId ?? 0, (i.UnitPrice ?? 0m) * (i.Quantity ?? 0))));
                if (!calc.Success)
                    return (null, calc.Error);

                discountAmount = calc.DiscountAmount;
                appliedCouponCode = coupon.Code;
                coupon.UsedCount += 1;
            }

            // A snapshot has no UserId: it cannot appear in or be edited via any buyer's address book.
            var snapshot = new Address
            {
                FullName = source.FullName,
                Phone = source.Phone,
                Street = source.Street,
                Street2 = source.Street2,
                PostalCode = source.PostalCode,
                City = source.City,
                State = source.State,
                Country = source.Country,
                IsDefault = false
            };
            db.Addresses.Add(snapshot);
            db.SaveChanges();
            var order = new Order
            {
                BuyerId = buyerId,
                AddressId = snapshot.Id,
                OrderDate = DateTime.UtcNow,
                TotalPrice = total,
                Status = "Pending",
                DiscountAmount = discountAmount,
                CouponCode = appliedCouponCode,
                GuestEmail = buyerId.HasValue ? null : request.GuestEmail,
                CheckoutRequestId = request.RequestId
            };
            db.Orders.Add(order);
            db.SaveChanges();
            foreach (var item in orderItems) { item.OrderId = order.Id; db.OrderItems.Add(item); }
            // Direct Buy It Now never mutates the cart; cart checkout removes purchased rows only.
            if (cart.Count > 0) db.CartItems.RemoveRange(cart);
            db.SaveChanges();
            // OrderItem IDs now exist. Link the exact entitlement in the same transaction.
            if (special)
            {
                var item = orderItems.Single();
                if (request.PurchaseType == PurchaseRules.AuctionBuyItNow)
                    db.AuctionResults.Add(new AuctionResult
                    {
                        ProductId = item.ProductId!.Value,
                        WinnerId = buyerId,
                        FinalPrice = item.UnitPrice,
                        Outcome = "BuyItNow",
                        ClosedAt = DateTime.UtcNow,
                        OrderItemId = item.Id
                    });
                else if (request.PurchaseType == PurchaseRules.AuctionWon) auctionResult!.OrderItemId = item.Id;
                else if (request.PurchaseType == PurchaseRules.BestOffer) acceptedOffer!.OrderItemId = item.Id;
                db.SaveChanges();
            }
            // Transactional outbox: rollback with the order, never call SMTP inside the transaction.
            // The idempotent previous-order path above never inserts a second message.
            var recipient = buyerId.HasValue
                ? db.Users.Where(u => u.Id == buyerId.Value).Select(u => u.Email).FirstOrDefault()
                : order.GuestEmail;
            db.OrderEmails.Add(OrderEmailRules.Create(order, snapshot, recipient, emailItems));
            db.SaveChanges();
            tx.Commit();
            return (order, "");
        });
    }

    public List<Order> GetByBuyer(int buyerId)
    {
        using var db = NewContext();
        return db.Orders.AsNoTracking()
            .Where(o => o.BuyerId == buyerId)
            .OrderByDescending(o => o.OrderDate)
            .ThenByDescending(o => o.Id)
            .ToList();
    }

    public Order? GetByIdForBuyer(int orderId, int buyerId)
    {
        using var db = NewContext();
        return db.Orders.AsNoTracking()
            .FirstOrDefault(o => o.Id == orderId && o.BuyerId == buyerId);
    }

    public bool UpdateStatus(int orderId, string status)
    {
        using var db = NewContext();
        var order = db.Orders.FirstOrDefault(o => o.Id == orderId);
        if (order == null) return false;
        order.Status = status;
        return db.SaveChanges() > 0;
    }

    public Order? GetByIdForGuest(int orderId, Guid checkoutRequestId)
    {
        using var db = NewContext();
        return db.Orders.AsNoTracking()
            .FirstOrDefault(o => o.Id == orderId && o.BuyerId == null && o.CheckoutRequestId == checkoutRequestId);
    }

    /// <summary>Atomically cancels a Pending order owned by the buyer and restores reserved inventory once.</summary>
    public (bool Success, string Error) CancelPending(int orderId, int buyerId)
    {
        using var context = NewContext();
        return context.Database.CreateExecutionStrategy().Execute<(bool Success, string Error)>(() =>
        {
            using var db = NewContext();
            using var tx = db.Database.BeginTransaction(IsolationLevel.Serializable);

            var order = db.Orders.FirstOrDefault(o => o.Id == orderId && o.BuyerId == buyerId);
            if (order == null)
                return (false, "Order not found.");

            if (!string.Equals(order.Status, "Pending", StringComparison.OrdinalIgnoreCase))
                return (false, $"Order #{order.Id} cannot be cancelled in status '{order.Status}'.");

            var items = db.OrderItems.Where(i => i.OrderId == order.Id).ToList();
            foreach (var item in items)
            {
                if (!item.ProductId.HasValue || (item.Quantity ?? 0) <= 0) continue;
                var inv = db.Inventories
                    .Where(i => i.ProductId == item.ProductId.Value)
                    .OrderBy(i => i.Id)
                    .FirstOrDefault();
                if (inv != null)
                {
                    inv.Quantity = (inv.Quantity ?? 0) + item.Quantity!.Value;
                    inv.LastUpdated = DateTime.UtcNow;
                }
            }

            if (!string.IsNullOrWhiteSpace(order.CouponCode))
            {
                var normalizedCode = CouponRules.Normalize(order.CouponCode);
                var coupon = db.Coupons
                    .FromSqlInterpolated($"SELECT * FROM dbo.[Coupon] WITH (UPDLOCK, HOLDLOCK) WHERE UPPER([code]) = {normalizedCode}")
                    .AsTracking()
                    .ToList()
                    .SingleOrDefault();
                if (coupon != null && coupon.UsedCount > 0)
                    coupon.UsedCount -= 1;
            }

            order.Status = "Cancelled";
            db.SaveChanges();
            tx.Commit();
            return (true, "");
        });
    }

    /// <summary>Buyer confirms receipt of a Paid/Confirmed/Shipped order, marking it Delivered.</summary>
    public (bool Success, string Error) MarkDelivered(int orderId, int buyerId)
    {
        using var context = NewContext();
        return context.Database.CreateExecutionStrategy().Execute<(bool Success, string Error)>(() =>
        {
            using var db = NewContext();
            using var tx = db.Database.BeginTransaction(IsolationLevel.Serializable);

            var order = db.Orders.FirstOrDefault(o => o.Id == orderId && o.BuyerId == buyerId);
            if (order == null)
                return (false, "Order not found.");

            var status = order.Status ?? "";
            if (!string.Equals(status, "Paid", StringComparison.OrdinalIgnoreCase) &&
                !string.Equals(status, "Confirmed", StringComparison.OrdinalIgnoreCase) &&
                !string.Equals(status, "Shipped", StringComparison.OrdinalIgnoreCase))
            {
                return (false, $"Order #{order.Id} cannot be marked as delivered in status '{order.Status}'.");
            }

            order.Status = "Delivered";
            var shipping = db.ShippingInfos.FirstOrDefault(s => s.OrderId == order.Id);
            if (shipping != null)
                shipping.Status = "Delivered";

            db.SaveChanges();
            tx.Commit();
            return (true, "");
        });
    }
}
