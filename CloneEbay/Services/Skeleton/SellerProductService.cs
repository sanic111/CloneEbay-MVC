using BusinessObjects.DTOs;
using BusinessObjects.Models;
using Repositories;

namespace Services;

/// <summary>Seller product CRUD, hide/show. Only verified sellers may publish. Owner: Group 2 (Seller).
/// Rules: controllers call this service only; this service calls repositories only (never DbContext).</summary>
public class SellerProductService : ISellerProductService
{
    private readonly IProductRepository _productRepository;
    private readonly IStoreRepository _storeRepository;

    public SellerProductService(IProductRepository productRepository, IStoreRepository storeRepository)
    {
        _productRepository = productRepository;
        _storeRepository = storeRepository;
    }

    public List<Product> GetBySeller(int sellerId)
        => throw new NotImplementedException("TODO (Group 2 (Seller)): implement GetBySeller");

    public ServiceResult<Product> Create(int sellerId, Product product)
        => throw new NotImplementedException("TODO (Group 2 (Seller)): implement Create");

    public ServiceResult Update(int sellerId, Product product)
        => throw new NotImplementedException("TODO (Group 2 (Seller)): implement Update");

    public ServiceResult SetVisibility(int sellerId, int productId, bool isActive)
        => throw new NotImplementedException("TODO (Group 2 (Seller)): implement SetVisibility");

    public ServiceResult Delete(int sellerId, int productId)
        => throw new NotImplementedException("TODO (Group 2 (Seller)): implement Delete");
}
