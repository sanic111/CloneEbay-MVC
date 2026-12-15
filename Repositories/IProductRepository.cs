using BusinessObjects.DTOs;
using BusinessObjects.Models;

namespace Repositories;

public interface IProductRepository
{
    PagedResult<ProductListItem> Search(ProductListQuery query);
    List<ProductListItem> GetLatest(int take);
    List<ProductListItem> GetRelated(int productId, int? categoryId, int take);
    List<ProductListItem> GetExplore(int productId, int? categoryId, int take);
    List<StoreItem> SearchStores(string? text, int take);
    ProductDetail? GetDetail(int id, int reviewTake = 20);
    Product? GetById(int id);
}
