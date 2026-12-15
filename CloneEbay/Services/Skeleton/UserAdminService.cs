using BusinessObjects.DTOs;
using BusinessObjects.Models;
using Repositories;

namespace Services;

/// <summary>Approve / lock / unlock accounts. Owner: Group 3 (Admin).
/// Rules: controllers call this service only; this service calls repositories only (never DbContext).</summary>
public class UserAdminService : IUserAdminService
{
    private readonly IUserRepository _userRepository;

    public UserAdminService(IUserRepository userRepository)
    {
        _userRepository = userRepository;
    }

    public List<User> GetAll()
        => throw new NotImplementedException("TODO (Group 3 (Admin)): implement GetAll");

    public ServiceResult Lock(int userId)
        => throw new NotImplementedException("TODO (Group 3 (Admin)): implement Lock");

    public ServiceResult Unlock(int userId)
        => throw new NotImplementedException("TODO (Group 3 (Admin)): implement Unlock");
}
