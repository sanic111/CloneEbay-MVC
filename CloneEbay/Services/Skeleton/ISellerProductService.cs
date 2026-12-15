using BusinessObjects.DTOs;
using BusinessObjects.Models;

namespace Services;

/// <summary>Seller product CRUD, hide/show. Only verified sellers may publish. Owner: Group 2 (Seller).</summary>
public interface ISellerProductService
{
    List<Product> GetBySeller(int sellerId);
    ServiceResult<Product> Create(int sellerId, Product product);
    ServiceResult Update(int sellerId, Product product);
    ServiceResult SetVisibility(int sellerId, int productId, bool isActive);
    ServiceResult Delete(int sellerId, int productId);
}
