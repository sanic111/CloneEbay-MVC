namespace BusinessObjects.Models;

public class AuctionResult
{
    public int ProductId { get; set; }
    public int? WinnerId { get; set; }
    public decimal? FinalPrice { get; set; }
    public string Outcome { get; set; } = "";
    public DateTime ClosedAt { get; set; }
    public int? OrderItemId { get; set; }
}
