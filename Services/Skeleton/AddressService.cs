using BusinessObjects.DTOs;
using BusinessObjects.Models;
using Repositories;

namespace Services;

/// <summary>Manage delivery addresses (many per user, one default). Owner: Member 3.
/// Rules: controllers call this service only; this service calls repositories only (never DbContext).</summary>
public class AddressService : IAddressService
{
    private readonly IAddressRepository _addressRepository;

    public AddressService(IAddressRepository addressRepository)
    {
        _addressRepository = addressRepository;
    }

    public List<Address> GetByUser(int userId)
        => throw new NotImplementedException("TODO (Member 3): implement GetByUser");

    public ServiceResult Save(int userId, Address address)
        => throw new NotImplementedException("TODO (Member 3): implement Save");

    public ServiceResult Delete(int userId, int addressId)
        => throw new NotImplementedException("TODO (Member 3): implement Delete");

    public ServiceResult SetDefault(int userId, int addressId)
        => throw new NotImplementedException("TODO (Member 3): implement SetDefault");
}
