using BusinessObjects.DTOs;
using BusinessObjects.Models;

namespace Services;

/// <summary>Seller store profile (name, banner, description) and verification. Owner: Group 2 (Seller).</summary>
public interface IStoreService
{
    Store? GetBySeller(int sellerId);
    ServiceResult UpdateProfile(int sellerId, Store store);
}
