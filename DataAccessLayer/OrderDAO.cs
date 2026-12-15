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

    // All writes share one DbContext and serializable transaction. A retry uses the same request ID.
    // Pending orders reserve stock; payment/cancellation must later finalize or release that reservation.
    public (Order? Order, string Error) CreatePending(int? buyerId, PlaceOrderRequest request, bool useCurrentCart = false)
    {
        using var context = NewContext();
        return context.Database.CreateExecutionStrategy().Execute<(Order? Order, string Error)>(() =>
        {
            using var db = NewContext();
            using var tx = db.Database.BeginTransaction(IsolationLevel.Serializable);
            var previous = db.Orders.AsNoTracking().FirstOrDefault(o => o.CheckoutRequestId == request.RequestId);
            if (previous != null)
                return previous.BuyerId == buyerId && (buyerId.HasValue || string.Equals(previous.GuestEmail, request.GuestEmail, StringComparison.OrdinalIgnoreCase))
                    ? (previous, "") : (null, "Invalid checkout request.");

            Address? source;
            if (buyerId.HasValue)
            {
                if (!db.Users.Any(u => u.Id == buyerId.Value)) return (null, "Buyer account not found.");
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
            foreach (var item in items.OrderBy(i => i.ProductId))
            {
                var product = db.Products.SingleOrDefault(p => p.Id == item.ProductId);
                if (product == null || !product.IsActive || product.IsAuction == true || !product.Price.HasValue || product.Price.Value <= 0)
                    return (null, "An item is no longer available for fixed-price purchase.");
                var price = product.Price.Value;
                if (!buyerId.HasValue && price >= 5000m) return (null, "Please sign in to purchase items priced at $5,000 or more.");
                if (!useCurrentCart && price != item.UnitPrice) return (null, "An item price changed. Refresh checkout and review the new price.");
                var inventory = db.Inventories.Where(i => i.ProductId == item.ProductId).OrderBy(i => i.Id).ToList();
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
                orderItems.Add(new OrderItem { ProductId = product.Id, Quantity = item.Quantity, UnitPrice = price });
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
                DiscountAmount = 0m,
                GuestEmail = buyerId.HasValue ? null : request.GuestEmail,
                CheckoutRequestId = request.RequestId
            };
            db.Orders.Add(order);
            db.SaveChanges();
            foreach (var item in orderItems) { item.OrderId = order.Id; db.OrderItems.Add(item); }
            // Direct Buy It Now never mutates the cart; cart checkout removes purchased rows only.
            if (cart.Count > 0) db.CartItems.RemoveRange(cart);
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

            order.Status = "Cancelled";
            db.SaveChanges();
            tx.Commit();
            return (true, "");
        });
    }
}
