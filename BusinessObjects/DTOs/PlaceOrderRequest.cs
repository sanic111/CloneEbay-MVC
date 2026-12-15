using BusinessObjects.Models;

namespace BusinessObjects.DTOs;

// Price is a review snapshot, never a trusted selling price.
public class CheckoutLineInput : CartInput
{
    public decimal UnitPrice { get; set; }
}

public class PlaceOrderRequest
{
    public Guid RequestId { get; set; }
    public bool Direct { get; set; }
    public string PurchaseType { get; set; } = "FixedPrice";
    public int? OfferId { get; set; }
    public int? AddressId { get; set; }
    public string? GuestEmail { get; set; }
    public Address? GuestAddress { get; set; }
    public string? CouponCode { get; set; }
    public List<CheckoutLineInput> Items { get; set; } = new();
}
