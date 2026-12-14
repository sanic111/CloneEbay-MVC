namespace BusinessObjects.Models;

public class Product
{
    public int Id { get; set; }
    public string? Title { get; set; }
    public string? Description { get; set; }
    public decimal? Price { get; set; }
    /// <summary>JSON array of urls or urls separated by ';' (see ImageHelper).</summary>
    public string? Images { get; set; }
    public int? CategoryId { get; set; }
    public int? SellerId { get; set; }
    public bool? IsAuction { get; set; }
    public DateTime? AuctionEndTime { get; set; }

    // database/05_thuy_auction_offer.sql. Seller settings stay server-side.
    public decimal? BuyItNowPrice { get; set; }
    public decimal? ReservePrice { get; set; }
    public bool BestOfferEnabled { get; set; }
    public decimal? AutoAcceptPrice { get; set; }
    public decimal? AutoDeclinePrice { get; set; }

    // ---- columns added by database/02_buyer_extensions.sql ----
    /// <summary>false = hidden product: it is not listed to buyers.</summary>
    public bool IsActive { get; set; } = true;
    public DateTime? CreatedAt { get; set; }

    public virtual Category? Category { get; set; }
    public virtual User? Seller { get; set; }
    public virtual ICollection<Review> Reviews { get; set; } = new List<Review>();
    public virtual ICollection<Inventory> Inventories { get; set; } = new List<Inventory>();
}
