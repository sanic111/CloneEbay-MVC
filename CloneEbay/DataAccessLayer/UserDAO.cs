using BusinessObjects.Models;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer;

/// <summary>Singleton DAO for User (Member 1).</summary>
public sealed class UserDAO : BaseDAO<User>
{
    private static readonly Lazy<UserDAO> _instance = new(() => new UserDAO());

    private UserDAO() { }

    public static UserDAO Instance => _instance.Value;

    /// <summary>Emails are stored lower-cased by the service layer, so the lookup can use the unique index.</summary>
    public User? GetByEmail(string normalizedEmail)
    {
        using var db = NewContext();
        return db.Users.AsNoTracking().FirstOrDefault(u => u.Email == normalizedEmail);
    }

    public bool EmailExists(string normalizedEmail)
    {
        using var db = NewContext();
        return db.Users.AsNoTracking().Any(u => u.Email == normalizedEmail);
    }

    /// <summary>Inserts the user. Returns null when the unique index on email rejects the row (race condition).</summary>
    public User? AddUser(User user)
    {
        try
        {
            return Add(user);
        }
        catch (DbUpdateException ex) when (
            ex.InnerException?.Message.Contains("duplicate key", StringComparison.OrdinalIgnoreCase) == true)
        {
            return null;
        }
    }

    public bool UpdateProfile(int id, string username, string? avatarUrl)
    {
        using var db = NewContext();
        var user = db.Users.FirstOrDefault(u => u.Id == id);
        if (user == null) return false;
        user.Username = username;
        user.AvatarURL = avatarUrl;
        db.SaveChanges();
        return true;
    }

    public bool UpdatePassword(int id, string passwordHash)
    {
        using var db = NewContext();
        var user = db.Users.FirstOrDefault(u => u.Id == id);
        if (user == null) return false;
        user.Password = passwordHash;
        db.SaveChanges();
        return true;
    }

    public bool ConfirmEmail(int id)
    {
        using var db = NewContext();
        var user = db.Users.FirstOrDefault(u => u.Id == id);
        if (user == null) return false;
        user.EmailConfirmed = true;
        user.EmailConfirmToken = null;
        user.EmailTokenExpiry = null;
        db.SaveChanges();
        return true;
    }

    public bool SetConfirmToken(int id, string token, DateTime expiryUtc)
    {
        using var db = NewContext();
        var user = db.Users.FirstOrDefault(u => u.Id == id);
        if (user == null) return false;
        user.EmailConfirmToken = token;
        user.EmailTokenExpiry = expiryUtc;
        db.SaveChanges();
        return true;
    }
}
