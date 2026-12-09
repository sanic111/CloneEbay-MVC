using BusinessObjects.Models;

namespace Repositories;

public interface IUserRepository
{
    User? GetById(int id);
    /// <summary>Email must already be normalized (trimmed + lower-case).</summary>
    User? GetByEmail(string normalizedEmail);
    bool EmailExists(string normalizedEmail);
    /// <summary>Null when the email is already taken (unique index).</summary>
    User? Add(User user);
    bool UpdateProfile(int id, string username, string? avatarUrl);
    bool UpdatePassword(int id, string passwordHash);
    bool ConfirmEmail(int id);
    bool SetConfirmToken(int id, string token, DateTime expiryUtc);
}
