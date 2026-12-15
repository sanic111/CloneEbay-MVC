using BusinessObjects.DTOs;
using BusinessObjects.Models;

namespace Repositories;

public interface ICouponRepository : IBaseRepository<Coupon>
{
    Coupon? GetByCode(string code);
    List<CouponSummaryDto> GetActiveSummaries(DateTime nowUtc);
    string? GetProductTitle(int productId);
}
