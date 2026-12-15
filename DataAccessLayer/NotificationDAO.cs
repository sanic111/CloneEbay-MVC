using BusinessObjects.Models;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer;

/// <summary>Singleton DAO for Notification. Owner: Member 5.</summary>
public sealed class NotificationDAO : BaseDAO<Notification>
{
    private static readonly Lazy<NotificationDAO> _instance = new(() => new NotificationDAO());

    private NotificationDAO() { }

    public static NotificationDAO Instance => _instance.Value;

    public List<Notification> GetByUser(int userId, string? type = null, bool unreadOnly = false, int take = 100)
    {
        using var db = NewContext();
        IQueryable<Notification> query = db.Notifications.AsNoTracking()
            .Where(n => n.UserId == userId);

        if (!string.IsNullOrWhiteSpace(type))
        {
            var normalized = type.Trim().ToLower();
            query = query.Where(n => n.Type.ToLower() == normalized);
        }

        if (unreadOnly)
            query = query.Where(n => !n.IsRead);

        return query
            .OrderByDescending(n => n.CreatedAt)
            .ThenByDescending(n => n.Id)
            .Take(take)
            .ToList();
    }

    public int GetUnreadCount(int userId)
    {
        using var db = NewContext();
        return db.Notifications.AsNoTracking()
            .Count(n => n.UserId == userId && !n.IsRead);
    }

    public bool MarkAsRead(int userId, int notificationId)
    {
        using var db = NewContext();
        var item = db.Notifications.FirstOrDefault(n => n.Id == notificationId && n.UserId == userId);
        if (item == null) return false;
        if (item.IsRead) return true;
        item.IsRead = true;
        return db.SaveChanges() > 0;
    }

    public int MarkAllAsRead(int userId)
    {
        using var db = NewContext();
        var unread = db.Notifications
            .Where(n => n.UserId == userId && !n.IsRead)
            .ToList();
        if (unread.Count == 0) return 0;

        foreach (var item in unread)
            item.IsRead = true;

        return db.SaveChanges();
    }

    public bool ExistsByTitle(int userId, string type, string title)
    {
        using var db = NewContext();
        return db.Notifications.AsNoTracking()
            .Any(n => n.UserId == userId && n.Type == type && n.Title == title);
    }
}
