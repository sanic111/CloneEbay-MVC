using BusinessObjects.Models;

namespace Services;

public interface IAccountService
{
    User? GetById(int userId);
    ServiceResult UpdateProfile(int userId, string? username, string? avatarUrl);
    ServiceResult ChangePassword(int userId, string? currentPassword, string? newPassword);
}
