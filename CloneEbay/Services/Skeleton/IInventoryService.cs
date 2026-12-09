using BusinessObjects.DTOs;
using BusinessObjects.Models;

namespace Services;

/// <summary>Stock management. Owner: Group 2 (Seller).</summary>
public interface IInventoryService
{
    Inventory? GetByProduct(int productId);
    ServiceResult AdjustQuantity(int productId, int delta);
}
