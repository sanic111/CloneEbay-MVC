namespace BusinessObjects.Models;

/// <summary>Table [OrderTable]. Owner: Member 3. Add navigation properties here when you need them
/// (and configure the relationship in CloneEbayContext.OnModelCreating).</summary>
public class Order
{
    public int Id { get; set; }
    public int? BuyerId { get; set; }
    public int? AddressId { get; set; }
    public DateTime? OrderDate { get; set; }
    public decimal? TotalPrice { get; set; }
    public string? Status { get; set; }
    public decimal? DiscountAmount { get; set; }
    public string? CouponCode { get; set; }
    public string? GuestEmail { get; set; }
    public Guid? CheckoutRequestId { get; set; }
}
