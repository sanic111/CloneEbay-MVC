using BusinessObjects.Models;

namespace BusinessObjects.Helpers;

/// <summary>Pure server-side validation and discount calculation for coupons (Member 5).</summary>
public static class CouponRules
{
    public static string Normalize(string? code) => code?.Trim().ToUpperInvariant() ?? "";

    public static (bool Success, string Error) ValidateCoupon(Coupon? coupon, DateTime nowUtc, int? productId = null)
    {
        if (coupon == null || string.IsNullOrWhiteSpace(coupon.Code))
            return (false, "Coupon code not found.");

        if (!coupon.DiscountPercent.HasValue || coupon.DiscountPercent.Value <= 0m || coupon.DiscountPercent.Value > 100m)
            return (false, "This coupon has an invalid discount configuration.");

        if (coupon.StartDate.HasValue && nowUtc < coupon.StartDate.Value)
            return (false, $"This coupon is not active yet (starts {coupon.StartDate.Value:dd/MM/yyyy}).");

        if (coupon.EndDate.HasValue && nowUtc > coupon.EndDate.Value)
            return (false, "This coupon has expired.");

        if (coupon.MaxUsage.HasValue && coupon.UsedCount >= coupon.MaxUsage.Value)
            return (false, "This coupon has reached its maximum usage limit.");

        if (coupon.ProductId.HasValue && productId.HasValue && coupon.ProductId.Value != productId.Value)
            return (false, "This coupon does not apply to the selected product.");

        return (true, "");
    }

    public static (bool Success, decimal Subtotal, decimal DiscountAmount, decimal FinalTotal, string Error) CalculateDiscount(
        Coupon coupon,
        IEnumerable<(int ProductId, decimal LineTotal)> lines)
    {
        var list = lines.ToList();
        var subtotal = list.Sum(x => x.LineTotal);
        if (subtotal <= 0m)
            return (false, 0m, 0m, 0m, "Order subtotal must be greater than zero.");

        var eligibleSubtotal = coupon.ProductId.HasValue
            ? list.Where(x => x.ProductId == coupon.ProductId.Value).Sum(x => x.LineTotal)
            : subtotal;

        if (eligibleSubtotal <= 0m)
            return (false, subtotal, 0m, subtotal, "This coupon only applies to a specific product not in your order.");

        var pct = coupon.DiscountPercent ?? 0m;
        var discount = Math.Round(eligibleSubtotal * (pct / 100m), 2, MidpointRounding.AwayFromZero);
        if (discount < 0m) discount = 0m;
        if (discount > subtotal) discount = subtotal;

        var finalTotal = Math.Max(0m, subtotal - discount);
        if (finalTotal <= 0m)
            return (false, subtotal, 0m, subtotal, "Order total after discount must remain greater than $0.00.");

        return (true, subtotal, discount, finalTotal, "");
    }
}
