using BusinessObjects.DTOs;
using BusinessObjects.Models;
using Services;
using Services.Integration;
using Xunit;

namespace CloneEbay.Tests;

public class Member4ServiceTests
{
    private readonly FakeOrderRepository _orders = new();
    private readonly FakeOrderItemRepository _orderItems = new();
    private readonly FakeAddressRepository _addresses = new();
    private readonly FakePaymentRepository _payments = new();
    private readonly FakeShippingInfoRepository _shipping = new();
    private readonly FakeReturnRequestRepository _returns = new();

    private PaymentService CreatePaymentService() => new(
        _payments,
        _orders,
        _shipping,
        new IPaymentGateway[] { new SimulatedPayPalGateway(), new CashOnDeliveryGateway() });

    private OrderService CreateOrderService() => new(
        _orders,
        _orderItems,
        new FakeAddressService(),
        _addresses,
        _payments,
        _shipping,
        _returns);

    private ReturnRequestService CreateReturnService() => new(_returns, _orders);

    [Fact]
    public void Pay_WithPayPal_MarksOrderPaidAndCreatesShipping()
    {
        _orders.Add(new Order { Id = 10, BuyerId = 1, TotalPrice = 120m, DiscountAmount = 20m, Status = "Pending" });
        var svc = CreatePaymentService();

        var result = svc.Pay(10, 1, "PayPal");

        Assert.True(result.Success);
        Assert.NotNull(result.Data);
        Assert.Equal("Paid", result.Data!.Status);
        Assert.Equal("PayPal", result.Data.Method);
        Assert.Equal(100m, result.Data.Amount);
        Assert.StartsWith("PP-", result.Data.TransactionId);
        Assert.Equal("Paid", _orders.GetById(10)!.Status);
        Assert.NotNull(_shipping.GetByOrderId(10));
    }

    [Fact]
    public void Pay_WithCod_MarksPaymentPendingAndOrderConfirmed()
    {
        _orders.Add(new Order { Id = 11, BuyerId = 1, TotalPrice = 50m, Status = "Pending" });
        var svc = CreatePaymentService();

        var result = svc.Pay(11, 1, "COD");

        Assert.True(result.Success);
        Assert.Equal("Pending", result.Data!.Status);
        Assert.Equal("COD", result.Data.Method);
        Assert.StartsWith("COD-", result.Data.TransactionId);
        Assert.Equal("Confirmed", _orders.GetById(11)!.Status);
    }

    [Fact]
    public void Pay_RejectsWrongBuyerOrNonPendingOrder()
    {
        _orders.Add(new Order { Id = 12, BuyerId = 2, TotalPrice = 50m, Status = "Pending" });
        _orders.Add(new Order { Id = 13, BuyerId = 1, TotalPrice = 50m, Status = "Paid" });
        var svc = CreatePaymentService();

        Assert.False(svc.Pay(12, 1, "PayPal").Success);
        Assert.False(svc.Pay(13, 1, "PayPal").Success);
        Assert.False(svc.Pay(12, 2, "Bitcoin").Success);
    }

    [Fact]
    public void GetOrderFullDetail_ReturnsAggregateForOwnerOnly()
    {
        _addresses.Add(new Address { Id = 5, FullName = "Buyer One", Street = "123 Main", City = "Hanoi", Country = "VN", Phone = "+84 900000000" });
        _orders.Add(new Order { Id = 20, BuyerId = 1, AddressId = 5, TotalPrice = 75m, Status = "Paid" });
        _orderItems.Details.Add(new OrderItemDetailDto { ProductId = 3, ProductTitle = "Mouse", Quantity = 1, UnitPrice = 75m });
        _payments.Add(new Payment { OrderId = 20, UserId = 1, Method = "PayPal", Status = "Paid", TransactionId = "PP-TEST" });
        _shipping.Add(new ShippingInfo { OrderId = 20, Carrier = "Standard", TrackingNumber = "TRK-20", Status = "Preparing" });

        var svc = CreateOrderService();

        var detail = svc.GetOrderFullDetail(1, 20);
        Assert.NotNull(detail);
        Assert.Single(detail!.Items);
        Assert.Equal("Buyer One", detail.ShippingAddress!.FullName);
        Assert.Equal("PP-TEST", detail.Payment!.TransactionId);
        Assert.Equal("TRK-20", detail.ShippingInfo!.TrackingNumber);

        Assert.Null(svc.GetOrderFullDetail(99, 20));
    }

    [Fact]
    public void ReturnRequest_Create_AllowsDeliveredOrderOnce()
    {
        _orders.Add(new Order { Id = 30, BuyerId = 1, TotalPrice = 40m, Status = "Delivered" });
        _orders.Add(new Order { Id = 31, BuyerId = 1, TotalPrice = 40m, Status = "Pending" });
        var svc = CreateReturnService();

        Assert.False(svc.Create(1, 31, "Wrong item").Success);
        Assert.False(svc.Create(1, 30, "bad").Success);
        Assert.True(svc.Create(1, 30, "Item arrived damaged in transit.").Success);
        Assert.False(svc.Create(1, 30, "Duplicate request").Success);
        Assert.Single(svc.GetByUser(1));
    }

    [Fact]
    public void PayForGuest_RequiresMatchingCheckoutRequestId()
    {
        var reqId = Guid.NewGuid();
        _orders.Add(new Order { Id = 40, BuyerId = null, GuestEmail = "guest@example.com", CheckoutRequestId = reqId, TotalPrice = 35m, Status = "Pending" });
        var svc = CreatePaymentService();

        Assert.False(svc.PayForGuest(40, Guid.NewGuid(), "PayPal").Success);
        var ok = svc.PayForGuest(40, reqId, "PayPal");
        Assert.True(ok.Success);
        Assert.Equal("Paid", _orders.GetById(40)!.Status);
        Assert.Null(ok.Data!.UserId);
    }

    [Fact]
    public void CancelPendingOrder_CancelsOnceAndRejectsPaidOrder()
    {
        _orders.Add(new Order { Id = 50, BuyerId = 1, TotalPrice = 60m, Status = "Pending" });
        _orders.Add(new Order { Id = 51, BuyerId = 1, TotalPrice = 60m, Status = "Paid" });
        var svc = CreateOrderService();

        Assert.True(svc.CancelPendingOrder(1, 50).Success);
        Assert.Equal("Cancelled", _orders.GetById(50)!.Status);
        Assert.False(svc.CancelPendingOrder(1, 50).Success);
        Assert.False(svc.CancelPendingOrder(1, 51).Success);
    }
}
