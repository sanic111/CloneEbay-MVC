using BusinessObjects.DTOs;
using BusinessObjects.Models;
using DataAccessLayer;

namespace Repositories;

public class CouponRepository : ICouponRepository
{
    public List<Coupon> GetAll() => CouponDAO.Instance.GetAll();
    public Coupon? GetById(int id) => CouponDAO.Instance.GetById(id);
    public Coupon Add(Coupon entity) => CouponDAO.Instance.Add(entity);
    public bool Update(Coupon entity) => CouponDAO.Instance.Update(entity);
    public bool Delete(int id) => CouponDAO.Instance.Delete(id);

    public Coupon? GetByCode(string code) => CouponDAO.Instance.GetByCode(code);
    public List<CouponSummaryDto> GetActiveSummaries(DateTime nowUtc) => CouponDAO.Instance.GetActiveSummaries(nowUtc);
    public string? GetProductTitle(int productId) => CouponDAO.Instance.GetProductTitle(productId);
}
