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
}
