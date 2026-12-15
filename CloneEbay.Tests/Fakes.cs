using BusinessObjects.DTOs;
using BusinessObjects.Models;
using Repositories;
using Services;
using Services.Email;

namespace CloneEbay.Tests;

public class FakeUserRepository : IUserRepository
{
    public List<User> Users { get; } = new();
    private int _nextId = 1;

    public User? GetById(int id) => Users.FirstOrDefault(u => u.Id == id);
    public User? GetByEmail(string normalizedEmail) => Users.FirstOrDefault(u => u.Email == normalizedEmail);
    public bool EmailExists(string normalizedEmail) => Users.Any(u => u.Email == normalizedEmail);

    public User? Add(User user)
    {
        if (EmailExists(user.Email ?? "")) return null;
        user.Id = _nextId++;
        Users.Add(user);
        return user;
    }

    public bool UpdateProfile(int id, string username, string? avatarUrl)
    {
        var u = GetById(id);
        if (u == null) return false;
        u.Username = username;
        u.AvatarURL = avatarUrl;
        return true;
    }

    public bool UpdatePassword(int id, string passwordHash)
    {
        var u = GetById(id);
        if (u == null) return false;
        u.Password = passwordHash;
        return true;
    }

    public bool ConfirmEmail(int id)
    {
        var u = GetById(id);
        if (u == null) return false;
        u.EmailConfirmed = true;
        u.EmailConfirmToken = null;
        u.EmailTokenExpiry = null;
        return true;
    }

    public bool SetConfirmToken(int id, string token, DateTime expiryUtc)
    {
        var u = GetById(id);
        if (u == null) return false;
        u.EmailConfirmToken = token;
        u.EmailTokenExpiry = expiryUtc;
        return true;
    }
}

public class FakeEmailService : IEmailService
{
    public List<(string To, string Subject, string Body)> Sent { get; } = new();

    public bool Send(string to, string subject, string htmlBody)
    {
        Sent.Add((to, subject, htmlBody));
        return true;
    }
}

public class FakeProductRepository : IProductRepository
{
    public List<ProductListItem> GetExplore(int productId, int? categoryId, int take)
    {
        return new List<ProductListItem>();
    }

    public List<StoreItem> SearchStores(string? text, int take)
    {
        return new List<StoreItem>();
    }
    public ProductListQuery? LastQuery { get; private set; }

    public PagedResult<ProductListItem> Search(ProductListQuery query)
    {
        LastQuery = query;
        return new PagedResult<ProductListItem> { Page = query.Page, PageSize = query.PageSize };
    }

    public List<ProductListItem> GetLatest(int take) => new();
    public List<ProductListItem> GetRelated(int productId, int? categoryId, int take) => new();
    public ProductDetail? GetDetail(int id, int reviewTake = 20) => null;
    public Product? GetById(int id) => null;
}

public class FakeOrderRepository : IOrderRepository
{
    public List<Order> Orders { get; } = new();
    private int _nextId = 1;

    public (Order? Order, string Error) CreatePending(int? buyerId, PlaceOrderRequest request, bool useCurrentCart = false)
        => (null, "Not used in unit test");

    public List<Order> GetByBuyer(int buyerId)
        => Orders.Where(o => o.BuyerId == buyerId).OrderByDescending(o => o.Id).ToList();

    public Order? GetByIdForBuyer(int orderId, int buyerId)
        => Orders.FirstOrDefault(o => o.Id == orderId && o.BuyerId == buyerId);

    public Order? GetByIdForGuest(int orderId, Guid checkoutRequestId)
        => Orders.FirstOrDefault(o => o.Id == orderId && o.BuyerId == null && o.CheckoutRequestId == checkoutRequestId);

    public bool UpdateStatus(int orderId, string status)
    {
        var order = Orders.FirstOrDefault(o => o.Id == orderId);
        if (order == null) return false;
        order.Status = status;
        return true;
    }

    public (bool Success, string Error) CancelPending(int orderId, int buyerId)
    {
        var order = Orders.FirstOrDefault(o => o.Id == orderId && o.BuyerId == buyerId);
        if (order == null) return (false, "Order not found.");
        if (!string.Equals(order.Status, "Pending", StringComparison.OrdinalIgnoreCase))
            return (false, $"Order #{order.Id} cannot be cancelled in status '{order.Status}'.");
        order.Status = "Cancelled";
        return (true, "");
    }

    public (bool Success, string Error) MarkDelivered(int orderId, int buyerId)
    {
        var order = Orders.FirstOrDefault(o => o.Id == orderId && o.BuyerId == buyerId);
        if (order == null) return (false, "Order not found.");
        if (!string.Equals(order.Status, "Paid", StringComparison.OrdinalIgnoreCase) &&
            !string.Equals(order.Status, "Confirmed", StringComparison.OrdinalIgnoreCase) &&
            !string.Equals(order.Status, "Shipped", StringComparison.OrdinalIgnoreCase))
            return (false, $"Order #{order.Id} cannot be marked as delivered in status '{order.Status}'.");
        order.Status = "Delivered";
        return (true, "");
    }

    public List<Order> GetAll() => Orders.ToList();
    public Order? GetById(int id) => Orders.FirstOrDefault(o => o.Id == id);
    public Order Add(Order entity) { if (entity.Id == 0) entity.Id = _nextId++; Orders.Add(entity); return entity; }
    public bool Update(Order entity) => true;
    public bool Delete(int id) => Orders.RemoveAll(o => o.Id == id) > 0;

    public CartLine? QuoteSpecial(int buyerId, int productId, string purchaseType, int? offerId)
    {
        throw new NotImplementedException();
    }
}

public class FakeOrderItemRepository : IOrderItemRepository
{
    public List<OrderItem> Items { get; } = new();
    public List<OrderItemDetailDto> Details { get; } = new();

    public List<OrderItem> GetByOrderId(int orderId) => Items.Where(i => i.OrderId == orderId).ToList();
    public List<OrderItemDetailDto> GetDetailsByOrderId(int orderId) => Details;
    public List<OrderItem> GetAll() => Items;
    public OrderItem? GetById(int id) => Items.FirstOrDefault(i => i.Id == id);
    public OrderItem Add(OrderItem entity) { Items.Add(entity); return entity; }
    public bool Update(OrderItem entity) => true;
    public bool Delete(int id) => Items.RemoveAll(i => i.Id == id) > 0;
}

public class FakeAddressRepository : IAddressRepository
{
    public List<Address> Addresses { get; } = new();
    public List<Address> GetByUser(int userId) => Addresses.Where(a => a.UserId == userId).ToList();
    public string? SaveForUser(int userId, Address address) => null;
    public string? SetDefaultForUser(int userId, int addressId) => null;
    public string? DeleteForUser(int userId, int addressId) => null;
    public List<Address> GetAll() => Addresses;
    public Address? GetById(int id) => Addresses.FirstOrDefault(a => a.Id == id);
    public Address Add(Address entity) { Addresses.Add(entity); return entity; }
    public bool Update(Address entity) => true;
    public bool Delete(int id) => Addresses.RemoveAll(a => a.Id == id) > 0;
}

public class FakePaymentRepository : IPaymentRepository
{
    public List<Payment> Payments { get; } = new();
    private int _nextId = 1;

    public Payment? GetByOrderId(int orderId) => Payments.LastOrDefault(p => p.OrderId == orderId);
    public List<Payment> GetByUserId(int userId) => Payments.Where(p => p.UserId == userId).ToList();
    public List<Payment> GetAll() => Payments;
    public Payment? GetById(int id) => Payments.FirstOrDefault(p => p.Id == id);
    public Payment Add(Payment entity) { entity.Id = _nextId++; Payments.Add(entity); return entity; }
    public bool Update(Payment entity) => true;
    public bool Delete(int id) => Payments.RemoveAll(p => p.Id == id) > 0;
}

public class FakeShippingInfoRepository : IShippingInfoRepository
{
    public List<ShippingInfo> Shippings { get; } = new();
    private int _nextId = 1;

    public ShippingInfo? GetByOrderId(int orderId) => Shippings.FirstOrDefault(s => s.OrderId == orderId);
    public List<ShippingInfo> GetAll() => Shippings;
    public ShippingInfo? GetById(int id) => Shippings.FirstOrDefault(s => s.Id == id);
    public ShippingInfo Add(ShippingInfo entity) { entity.Id = _nextId++; Shippings.Add(entity); return entity; }
    public bool Update(ShippingInfo entity) => true;
    public bool Delete(int id) => Shippings.RemoveAll(s => s.Id == id) > 0;
}

public class FakeReturnRequestRepository : IReturnRequestRepository
{
    public List<ReturnRequest> Requests { get; } = new();
    private int _nextId = 1;

    public List<ReturnRequest> GetByUser(int userId) => Requests.Where(r => r.UserId == userId).ToList();
    public ReturnRequest? GetByOrderId(int orderId, int userId) => Requests.FirstOrDefault(r => r.OrderId == orderId && r.UserId == userId);
    public bool ExistsForOrder(int orderId, int userId) => Requests.Any(r => r.OrderId == orderId && r.UserId == userId);
    public List<ReturnRequest> GetAll() => Requests;
    public ReturnRequest? GetById(int id) => Requests.FirstOrDefault(r => r.Id == id);
    public ReturnRequest Add(ReturnRequest entity) { entity.Id = _nextId++; Requests.Add(entity); return entity; }
    public bool Update(ReturnRequest entity) => true;
    public bool Delete(int id) => Requests.RemoveAll(r => r.Id == id) > 0;
}

public class FakeAddressService : IAddressService
{
    public List<Address> GetByUser(int userId) => new();
    public ServiceResult Save(int userId, Address address) => ServiceResult.Ok();
    public ServiceResult Delete(int userId, int addressId) => ServiceResult.Ok();
    public ServiceResult SetDefault(int userId, int addressId) => ServiceResult.Ok();
    public ServiceResult ValidateGuest(string? email, Address address) => ServiceResult.Ok();
}
