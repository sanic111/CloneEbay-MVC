namespace BusinessObjects.Models;

// SQL script 05. Never bind this entity directly to a browser request.
public sealed class Offer
{
    public int Id { get; set; }
    public int ProductId { get; set; }
    public int BuyerId { get; set; }
    public decimal Amount { get; set; }
    public string Status { get; set; } = "Pending";
    public DateTime CreatedAt { get; set; }
    public DateTime ExpiresAt { get; set; }
    public decimal? AcceptedPrice { get; set; }
    public Guid RequestId { get; set; }
    public int? OrderItemId { get; set; }
}
