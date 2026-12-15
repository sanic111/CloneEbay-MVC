using BusinessObjects.Models;
using DataAccessLayer;

namespace Repositories;

public class AddressRepository : IAddressRepository
{
    public List<Address> GetAll() => AddressDAO.Instance.GetAll();
    public Address? GetById(int id) => AddressDAO.Instance.GetById(id);
    public Address Add(Address entity) => AddressDAO.Instance.Add(entity);
    public bool Update(Address entity) => AddressDAO.Instance.Update(entity);
    public bool Delete(int id) => AddressDAO.Instance.Delete(id);
    public List<Address> GetByUser(int userId) => AddressDAO.Instance.GetByUser(userId);
    public string? SaveForUser(int userId, Address address) => AddressDAO.Instance.SaveForUser(userId, address);
    public string? SetDefaultForUser(int userId, int addressId) => AddressDAO.Instance.SetDefaultForUser(userId, addressId);
    public string? DeleteForUser(int userId, int addressId) => AddressDAO.Instance.DeleteForUser(userId, addressId);
}
