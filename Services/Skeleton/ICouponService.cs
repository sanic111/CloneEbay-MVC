using BusinessObjects.DTOs;
using BusinessObjects.Models;

namespace Services;

/// <summary>Coupons: validate a code and compute the discount. Owner: Member 5.</summary>
public interface ICouponService
{
    ServiceResult<Coupon> Validate(string code, int? productId);
    List<CouponSummaryDto> GetActiveCoupons();
    ServiceResult<CouponCheckoutPreviewDto> PreviewForLines(string code, IEnumerable<CartLine> lines);
}
