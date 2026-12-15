using BusinessObjects.DTOs;
using BusinessObjects.Helpers;
using BusinessObjects.Models;
using Repositories;

namespace Services;

/// <summary>Coupons: validate a code and compute the discount. Owner: Member 5.
/// Rules: controllers call this service only; this service calls repositories only (never DbContext).</summary>
public class CouponService : ICouponService
{
    private readonly ICouponRepository _couponRepository;

    public CouponService(ICouponRepository couponRepository)
    {
        _couponRepository = couponRepository;
    }

    public ServiceResult<Coupon> Validate(string code, int? productId)
    {
        var normalized = CouponRules.Normalize(code);
        if (string.IsNullOrEmpty(normalized))
            return ServiceResult<Coupon>.Fail("Please enter a coupon code.");

        var coupon = _couponRepository.GetByCode(normalized);
        var (ok, error) = CouponRules.ValidateCoupon(coupon, DateTime.UtcNow, productId);
        if (!ok || coupon == null)
            return ServiceResult<Coupon>.Fail(error);

        return ServiceResult<Coupon>.Ok(coupon, $"Coupon {coupon.Code} is valid ({coupon.DiscountPercent:0.##}% off).");
    }

    public List<CouponSummaryDto> GetActiveCoupons()
        => _couponRepository.GetActiveSummaries(DateTime.UtcNow);

    public ServiceResult<CouponCheckoutPreviewDto> PreviewForLines(string code, IEnumerable<CartLine> lines)
    {
        var availableLines = lines?.Where(l => l != null && l.Available && l.LineTotal > 0).ToList() ?? new List<CartLine>();
        if (availableLines.Count == 0)
            return ServiceResult<CouponCheckoutPreviewDto>.Fail("Add available items to checkout before applying a coupon.");

        var validation = Validate(code, null);
        if (!validation.Success || validation.Data == null)
            return ServiceResult<CouponCheckoutPreviewDto>.Fail(validation.Message);

        var coupon = validation.Data;
        var calc = CouponRules.CalculateDiscount(
            coupon,
            availableLines.Select(l => (l.ProductId, l.LineTotal)));

        if (!calc.Success)
            return ServiceResult<CouponCheckoutPreviewDto>.Fail(calc.Error);

        var productTitle = coupon.ProductId.HasValue
            ? _couponRepository.GetProductTitle(coupon.ProductId.Value)
            : null;

        return ServiceResult<CouponCheckoutPreviewDto>.Ok(new CouponCheckoutPreviewDto
        {
            Code = coupon.Code ?? CouponRules.Normalize(code),
            DiscountPercent = coupon.DiscountPercent ?? 0m,
            Subtotal = calc.Subtotal,
            DiscountAmount = calc.DiscountAmount,
            FinalTotal = calc.FinalTotal,
            ProductId = coupon.ProductId,
            ProductTitle = productTitle
        }, $"Applied {coupon.Code}: saved ${calc.DiscountAmount:N2} ({coupon.DiscountPercent:0.##}% off).");
    }
}
