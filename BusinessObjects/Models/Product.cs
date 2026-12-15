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
    // ---- columns added by database/07_product_detail_advanced_search.sql ----
    /// <summary>Display text such as "New", "New with box", "Used".</summary>
    public string? ItemCondition { get; set; }
    public string? Subtitle { get; set; }
    public string? Brand { get; set; }
    /// <summary>Struck-through "List price"; a sale item when it is higher than Price.</summary>
    public decimal? ListPrice { get; set; }
    /// <summary>JSON object {"Name":"Value"} shown in "Item specifics".</summary>
    public string? ItemSpecifics { get; set; }
    /// <summary>JSON object {"Size":["S","M"],"Color":["Blue"]} shown as drop-downs.</summary>
    public string? Variants { get; set; }
    public string? ItemLocation { get; set; }
    /// <summary>ISO country code of the item location.</summary>
    public string? ItemCountry { get; set; }
    /// <summary>"Worldwide" or a comma separated list of ISO country codes.</summary>
    public string ShipsTo { get; set; } = "Worldwide";
    public decimal? ShippingCost { get; set; }
    public bool FreeShipping { get; set; }
    public bool LocalPickup { get; set; }
    public bool ReturnsAccepted { get; set; }
    public bool FreeReturns { get; set; }
    public int? ReturnDays { get; set; }
    public bool AuthorizedSeller { get; set; }
    public bool ListedAsLot { get; set; }
    public bool BenefitsCharity { get; set; }
    public bool AuthenticityGuarantee { get; set; }
    public int SoldCount { get; set; }
    public int WatchCount { get; set; }

    // ---- columns added by database/02_buyer_extensions.sql ----
    /// <summary>false = hidden product: it is not listed to buyers.</summary>
    public bool IsActive { get; set; } = true;
    public DateTime? CreatedAt { get; set; }

    public virtual Category? Category { get; set; }
    public virtual User? Seller { get; set; }
    public virtual ICollection<Review> Reviews { get; set; } = new List<Review>();
    public virtual ICollection<Inventory> Inventories { get; set; } = new List<Inventory>();
}
