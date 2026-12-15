using BusinessObjects.Models;
using DataAccessLayer;

namespace Repositories;

public class UserRepository : IUserRepository
{
    public User? GetById(int id) => UserDAO.Instance.GetById(id);
    public User? GetByEmail(string normalizedEmail) => UserDAO.Instance.GetByEmail(normalizedEmail);
    public bool EmailExists(string normalizedEmail) => UserDAO.Instance.EmailExists(normalizedEmail);
    public User? Add(User user) => UserDAO.Instance.AddUser(user);
    public bool UpdateProfile(int id, string username, string? avatarUrl) => UserDAO.Instance.UpdateProfile(id, username, avatarUrl);
    public bool UpdatePassword(int id, string passwordHash) => UserDAO.Instance.UpdatePassword(id, passwordHash);
    public bool ConfirmEmail(int id) => UserDAO.Instance.ConfirmEmail(id);
    public bool SetConfirmToken(int id, string token, DateTime expiryUtc) => UserDAO.Instance.SetConfirmToken(id, token, expiryUtc);
}
