using BusinessObjects.DTOs;
using BusinessObjects.Models;
using Repositories;
using Services.Email;

namespace CloneEbay.Tests;

public class FakeUserRepository : IUserRepository
{
    public List<User> Users { get; } = new();
    private int _nextId = 1;

    public User? GetById(int id) => Users.FirstOrDefault(u => u.Id == id);
    public User? GetByEmail(string normalizedEmail) => Users.FirstOrDefault(u => u.Email == normalizedEmail);
    public bool EmailExists(string normalizedEmail) => Users.Any(u => u.Email == normalizedEmail);

    public User? Add(User user)
    {
        if (EmailExists(user.Email ?? "")) return null;
        user.Id = _nextId++;
        Users.Add(user);
        return user;
    }

    public bool UpdateProfile(int id, string username, string? avatarUrl)
    {
        var u = GetById(id);
        if (u == null) return false;
        u.Username = username;
        u.AvatarURL = avatarUrl;
        return true;
    }

    public bool UpdatePassword(int id, string passwordHash)
    {
        var u = GetById(id);
        if (u == null) return false;
        u.Password = passwordHash;
        return true;
    }

    public bool ConfirmEmail(int id)
    {
        var u = GetById(id);
        if (u == null) return false;
        u.EmailConfirmed = true;
        u.EmailConfirmToken = null;
        u.EmailTokenExpiry = null;
        return true;
    }

    public bool SetConfirmToken(int id, string token, DateTime expiryUtc)
    {
        var u = GetById(id);
        if (u == null) return false;
        u.EmailConfirmToken = token;
        u.EmailTokenExpiry = expiryUtc;
        return true;
    }
}

public class FakeEmailService : IEmailService
{
    public List<(string To, string Subject, string Body)> Sent { get; } = new();

    public bool Send(string to, string subject, string htmlBody)
    {
        Sent.Add((to, subject, htmlBody));
        return true;
    }
}

public class FakeProductRepository : IProductRepository
{
    public ProductListQuery? LastQuery { get; private set; }

    public PagedResult<ProductListItem> Search(ProductListQuery query)
    {
        LastQuery = query;
        return new PagedResult<ProductListItem> { Page = query.Page, PageSize = query.PageSize };
    }

    public List<ProductListItem> GetLatest(int take) => new();
    public List<ProductListItem> GetRelated(int productId, int? categoryId, int take) => new();
    public List<ProductListItem> GetExplore(int productId, int? categoryId, int take) => new();
    public List<StoreItem> SearchStores(string? text, int take) => new();
    public ProductDetail? GetDetail(int id, int reviewTake = 20) => null;
    public Product? GetById(int id) => null;
}
