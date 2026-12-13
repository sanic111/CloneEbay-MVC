using BusinessObjects.Models;

namespace Repositories;

public interface IAddressRepository : IBaseRepository<Address>
{
    List<Address> GetByUser(int userId);
    string? SaveForUser(int userId, Address address);
    string? SetDefaultForUser(int userId, int addressId);
    string? DeleteForUser(int userId, int addressId);
}
