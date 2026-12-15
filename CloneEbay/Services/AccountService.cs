using BusinessObjects.Models;
using Microsoft.Extensions.Logging;
using Repositories;
using Services.Security;
using Services.Validation;

namespace Services;

/// <summary>Member 1: personal information.</summary>
public class AccountService : IAccountService
{
    private readonly IUserRepository _users;
    private readonly IPasswordHasher _hasher;
    private readonly ILogger<AccountService> _logger;

    public AccountService(IUserRepository users, IPasswordHasher hasher, ILogger<AccountService> logger)
    {
        _users = users;
        _hasher = hasher;
        _logger = logger;
    }

    public User? GetById(int userId) => userId <= 0 ? null : _users.GetById(userId);

    public ServiceResult UpdateProfile(int userId, string? username, string? avatarUrl)
    {
        var user = GetById(userId);
        if (user == null) return ServiceResult.Fail("Account not found.", "NOT_FOUND");

        var error = ValidationHelper.Required(username, "Username", 100)
                    ?? ValidationHelper.Optional(avatarUrl, "Avatar url", 500);
        if (error != null) return ServiceResult.Fail(error, "VALIDATION");

        var avatar = string.IsNullOrWhiteSpace(avatarUrl) ? null : avatarUrl.Trim();
        _users.UpdateProfile(userId, username!.Trim(), avatar);
        _logger.LogInformation("User {UserId} updated the profile", userId);
        return ServiceResult.Ok("Profile updated successfully.");
    }

    public ServiceResult ChangePassword(int userId, string? currentPassword, string? newPassword)
    {
        var user = GetById(userId);
        if (user == null) return ServiceResult.Fail("Account not found.", "NOT_FOUND");

        if (string.IsNullOrEmpty(currentPassword))
            return ServiceResult.Fail("Current password is required.", "VALIDATION");
        if (!_hasher.Verify(currentPassword, user.Password ?? ""))
            return ServiceResult.Fail("Current password is incorrect.", "WRONG_PASSWORD");

        var error = ValidationHelper.Password(newPassword, "New password");
        if (error != null) return ServiceResult.Fail(error, "VALIDATION");

        _users.UpdatePassword(userId, _hasher.Hash(newPassword!));
        _logger.LogInformation("User {UserId} changed the password", userId);
        return ServiceResult.Ok("Password changed successfully.");
    }
}
