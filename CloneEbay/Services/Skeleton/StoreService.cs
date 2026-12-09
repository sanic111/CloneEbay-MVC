using BusinessObjects.DTOs;
using BusinessObjects.Models;
using Repositories;

namespace Services;

/// <summary>Seller store profile (name, banner, description) and verification. Owner: Group 2 (Seller).
/// Rules: controllers call this service only; this service calls repositories only (never DbContext).</summary>
public class StoreService : IStoreService
{
    private readonly IStoreRepository _storeRepository;

    public StoreService(IStoreRepository storeRepository)
    {
        _storeRepository = storeRepository;
    }

    public Store? GetBySeller(int sellerId)
        => throw new NotImplementedException("TODO (Group 2 (Seller)): implement GetBySeller");

    public ServiceResult UpdateProfile(int sellerId, Store store)
        => throw new NotImplementedException("TODO (Group 2 (Seller)): implement UpdateProfile");
}
