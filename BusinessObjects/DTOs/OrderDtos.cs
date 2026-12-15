using BusinessObjects.Models;

namespace BusinessObjects.DTOs;

public class OrderItemDetailDto
{
    public int ProductId { get; set; }
    public string ProductTitle { get; set; } = "";
    public string? ProductImage { get; set; }
    public int Quantity { get; set; }
    public decimal UnitPrice { get; set; }
    public decimal LineTotal => Quantity * UnitPrice;
}

public class OrderDetailDto
{
    public Order Order { get; set; } = new();
    public List<OrderItemDetailDto> Items { get; set; } = new();
    public Address? ShippingAddress { get; set; }
    public Payment? Payment { get; set; }
    public ShippingInfo? ShippingInfo { get; set; }
    public ReturnRequest? ReturnRequest { get; set; }
}

public class ConfirmCheckoutRequest
{
    public PlaceOrderRequest Order { get; set; } = new();
    public string PaymentMethod { get; set; } = "PayPal";
}
