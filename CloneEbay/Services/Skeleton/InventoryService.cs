using BusinessObjects.DTOs;
using BusinessObjects.Models;
using Repositories;

namespace Services;

/// <summary>Stock management. Owner: Group 2 (Seller).
/// Rules: controllers call this service only; this service calls repositories only (never DbContext).</summary>
public class InventoryService : IInventoryService
{
    private readonly IInventoryRepository _inventoryRepository;

    public InventoryService(IInventoryRepository inventoryRepository)
    {
        _inventoryRepository = inventoryRepository;
    }

    public Inventory? GetByProduct(int productId)
        => throw new NotImplementedException("TODO (Group 2 (Seller)): implement GetByProduct");

    public ServiceResult AdjustQuantity(int productId, int delta)
        => throw new NotImplementedException("TODO (Group 2 (Seller)): implement AdjustQuantity");
}
