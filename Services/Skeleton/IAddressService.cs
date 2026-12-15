using BusinessObjects.DTOs;
using BusinessObjects.Models;

namespace Services;

/// <summary>Manage delivery addresses (many per user, one default). Owner: Member 3.</summary>
public interface IAddressService
{
    List<Address> GetByUser(int userId);
    ServiceResult ValidateGuest(string? email, Address address);
    ServiceResult Save(int userId, Address address);
    ServiceResult Delete(int userId, int addressId);
    ServiceResult SetDefault(int userId, int addressId);
}
