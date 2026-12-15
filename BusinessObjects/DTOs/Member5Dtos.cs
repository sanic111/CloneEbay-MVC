namespace BusinessObjects.DTOs;

public static class NotificationTypes
{
    public const string Order = "Order";
    public const string Promotion = "Promotion";
    public const string Feedback = "Feedback";

    public static readonly string[] All = { Order, Promotion, Feedback };
}

public class ReviewableItemDto
{
    public int OrderId { get; set; }
    public DateTime? OrderDate { get; set; }
    public int ProductId { get; set; }
    public string ProductTitle { get; set; } = "";
    public string? ProductImage { get; set; }
    public decimal UnitPrice { get; set; }
}

public class BuyerReviewDto
{
    public int Id { get; set; }
    public int ProductId { get; set; }
    public string ProductTitle { get; set; } = "";
    public string? ProductImage { get; set; }
    public int Rating { get; set; }
    public string? Comment { get; set; }
    public DateTime? CreatedAt { get; set; }
}

public class CouponSummaryDto
{
    public int Id { get; set; }
    public string Code { get; set; } = "";
    public decimal DiscountPercent { get; set; }
    public DateTime? StartDate { get; set; }
    public DateTime? EndDate { get; set; }
    public int? MaxUsage { get; set; }
    public int UsedCount { get; set; }
    public int? ProductId { get; set; }
    public string? ProductTitle { get; set; }
    public bool IsActiveNow { get; set; }
    public int? RemainingUses => MaxUsage.HasValue ? Math.Max(0, MaxUsage.Value - UsedCount) : null;
}

public class CouponCheckoutPreviewDto
{
    public string Code { get; set; } = "";
    public decimal DiscountPercent { get; set; }
    public decimal Subtotal { get; set; }
    public decimal DiscountAmount { get; set; }
    public decimal FinalTotal { get; set; }
    public int? ProductId { get; set; }
    public string? ProductTitle { get; set; }
}

public class CouponCheckoutRequest
{
    public string? Code { get; set; }
    public bool Direct { get; set; }
    public int? ProductId { get; set; }
    public int Quantity { get; set; } = 1;
    public string PurchaseType { get; set; } = "FixedPrice";
    public int? OfferId { get; set; }
    public List<CheckoutLineInput>? Items { get; set; }
}
