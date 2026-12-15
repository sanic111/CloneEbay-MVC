using BusinessObjects.DTOs;
using BusinessObjects.Helpers;
using BusinessObjects.Models;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer;

/// <summary>Singleton DAO for Coupon. Owner: Member 5.</summary>
public sealed class CouponDAO : BaseDAO<Coupon>
{
    private static readonly Lazy<CouponDAO> _instance = new(() => new CouponDAO());

    private CouponDAO() { }

    public static CouponDAO Instance => _instance.Value;

    public Coupon? GetByCode(string code)
    {
        var normalized = CouponRules.Normalize(code);
        if (string.IsNullOrEmpty(normalized)) return null;

        using var db = NewContext();
        return db.Coupons.AsNoTracking()
            .FirstOrDefault(c => c.Code != null && c.Code.ToUpper() == normalized);
    }

    public List<CouponSummaryDto> GetActiveSummaries(DateTime nowUtc)
    {
        using var db = NewContext();
        var rows = (from c in db.Coupons.AsNoTracking()
                    join p in db.Products.AsNoTracking() on c.ProductId equals p.Id into pg
                    from p in pg.DefaultIfEmpty()
                    where c.Code != null
                          && c.DiscountPercent != null && c.DiscountPercent > 0
                          && (c.StartDate == null || c.StartDate <= nowUtc)
                          && (c.EndDate == null || c.EndDate >= nowUtc)
                          && (c.MaxUsage == null || c.UsedCount < c.MaxUsage)
                    orderby c.DiscountPercent descending, c.EndDate ascending, c.Id ascending
                    select new CouponSummaryDto
                    {
                        Id = c.Id,
                        Code = c.Code!,
                        DiscountPercent = c.DiscountPercent ?? 0m,
                        StartDate = c.StartDate,
                        EndDate = c.EndDate,
                        MaxUsage = c.MaxUsage,
                        UsedCount = c.UsedCount,
                        ProductId = c.ProductId,
                        ProductTitle = p != null ? p.Title : null,
                        IsActiveNow = true
                    }).ToList();

        return rows;
    }

    public string? GetProductTitle(int productId)
    {
        using var db = NewContext();
        return db.Products.AsNoTracking()
            .Where(p => p.Id == productId)
            .Select(p => p.Title)
            .FirstOrDefault();
    }
}
