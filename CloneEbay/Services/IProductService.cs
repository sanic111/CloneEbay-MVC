using BusinessObjects.DTOs;

namespace Services;

public interface IProductService
{
    PagedResult<ProductListItem> Search(ProductListQuery query);
    List<ProductListItem> GetLatest(int take);
    ProductDetail? GetDetail(int id);
    List<ProductListItem> GetRelated(ProductDetail product, int take = 4);
}
