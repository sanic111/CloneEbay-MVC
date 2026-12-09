using BusinessObjects.DTOs;
using BusinessObjects.Models;
using DataAccessLayer;

namespace Repositories;

public class ProductRepository : IProductRepository
{
    public PagedResult<ProductListItem> Search(ProductListQuery query) => ProductDAO.Instance.Search(query);
    public List<ProductListItem> GetLatest(int take) => ProductDAO.Instance.GetLatest(take);
    public List<ProductListItem> GetRelated(int productId, int? categoryId, int take) => ProductDAO.Instance.GetRelated(productId, categoryId, take);
    public ProductDetail? GetDetail(int id, int reviewTake = 20) => ProductDAO.Instance.GetDetail(id, reviewTake);
    public Product? GetById(int id) => ProductDAO.Instance.GetById(id);
}
