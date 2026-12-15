using BusinessObjects.DTOs;
using BusinessObjects.Models;
using Repositories;
using Services;
using Xunit;

namespace CloneEbay.Tests;

public class OrderServiceTests
{
    private sealed class RecordingOrderRepository : IOrderRepository
    {
        public int Calls { get; private set; }
        public int? BuyerId { get; private set; }
        public PlaceOrderRequest? Request { get; private set; }
        public (Order? Order, string Error) CreatePending(int? buyerId, PlaceOrderRequest request, bool useCurrentCart = false)
        {
            Calls++; BuyerId = buyerId; Request = request;
            return (new Order { Id = 42, BuyerId = buyerId, Status = "Pending", TotalPrice = 15m }, "");
        }
        public CartLine? QuoteSpecial(int buyerId, int productId, string purchaseType, int? offerId) => null;
        public List<Order> GetAll() => throw new NotImplementedException();
        public Order? GetById(int id) => throw new NotImplementedException();
        public Order Add(Order entity) => throw new NotImplementedException();
        public bool Update(Order entity) => throw new NotImplementedException();
        public bool Delete(int id) => throw new NotImplementedException();
        public List<Order> GetByBuyer(int buyerId) => throw new NotImplementedException();
        public Order? GetByIdForBuyer(int orderId, int buyerId) => throw new NotImplementedException();
        public Order? GetByIdForGuest(int orderId, Guid checkoutRequestId) => throw new NotImplementedException();
        public bool UpdateStatus(int orderId, string status) => throw new NotImplementedException();
        public (bool Success, string Error) CancelPending(int orderId, int buyerId) => throw new NotImplementedException();
        public (bool Success, string Error) MarkDelivered(int orderId, int buyerId) => throw new NotImplementedException();
    }
    private static OrderService Build(RecordingOrderRepository repo) => new(repo, new OrderItemRepository(), new AddressService(new AddressRepository()));
    private static PlaceOrderRequest Input() => new()
    {
        RequestId = Guid.NewGuid(),
        Direct = true,
        Items = new() { new() { ProductId = 1, Quantity = 1, UnitPrice = 15m } }
    };
    [Fact]
    public void SignedInRequiresAddress()
    {
        var repo = new RecordingOrderRepository();
        var result = Build(repo).PlaceOrder(5, Input());
        Assert.False(result.Success); Assert.Equal(0, repo.Calls);
    }
    [Fact]
    public void SignedInDelegatesToAtomicRepository()
    {
        var repo = new RecordingOrderRepository(); var input = Input(); input.AddressId = 3;
        var result = Build(repo).PlaceOrder(5, input);
        Assert.True(result.Success); Assert.Equal(1, repo.Calls); Assert.Equal(5, repo.BuyerId); Assert.Equal("Pending", result.Data!.Status);
    }
    [Fact]
    public void GuestRequiresEmailAndAddress()
    {
        var repo = new RecordingOrderRepository(); var input = Input();
        Assert.False(Build(repo).PlaceOrder(null, input).Success); Assert.Equal(0, repo.Calls);
    }
    [Fact]
    public void GuestPassesValidatedAddressWithoutBuyerAccount()
    {
        var repo = new RecordingOrderRepository(); var input = Input();
        input.GuestEmail = " guest@example.com ";
        input.GuestAddress = new Address { FullName = "Test Buyer", Phone = "+84 912345678", Street = "123 Test Street", City = "Phường Cầu Giấy", State = "Hà Nội", Country = "Vietnam", PostalCode = "11314" };
        var result = Build(repo).PlaceOrder(null, input);
        Assert.True(result.Success); Assert.Null(repo.BuyerId); Assert.Equal("guest@example.com", repo.Request!.GuestEmail);
    }
    [Theory]
    [InlineData("AuctionWon", null)]
    [InlineData("AuctionBuyItNow", null)]
    [InlineData("BestOffer", 7)]
    public void SpecialPurchaseRequiresAccountAndDirectSingleItem(string type, int? offerId)
    {
        var repo = new RecordingOrderRepository(); var service = Build(repo); var input = Input();
        input.PurchaseType = type; input.OfferId = offerId; input.AddressId = 3;
        Assert.False(service.PlaceOrder(null, input).Success);
        input.Direct = false; Assert.False(service.PlaceOrder(5, input).Success);
        input.Direct = true; input.Items[0].Quantity = 2; Assert.False(service.PlaceOrder(5, input).Success);
        input.Items[0].Quantity = 1; Assert.True(service.PlaceOrder(5, input).Success);
        Assert.Equal(1, repo.Calls);
    }
    [Fact]
    public void LegacyCouponIsNotSilentlyApplied()
    {
        var repo = new RecordingOrderRepository();
        Assert.False(Build(repo).PlaceOrder(5, 3, "TEST").Success); Assert.Equal(0, repo.Calls);
    }
}
