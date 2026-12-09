using BusinessObjects.DTOs;
using BusinessObjects.Models;

namespace Services;

/// <summary>Approve / lock / unlock accounts. Owner: Group 3 (Admin).</summary>
public interface IUserAdminService
{
    List<User> GetAll();
    ServiceResult Lock(int userId);
    ServiceResult Unlock(int userId);
}
