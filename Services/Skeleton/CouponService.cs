using BusinessObjects.DTOs;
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
        => throw new NotImplementedException("TODO (Member 5): implement Validate");
}
