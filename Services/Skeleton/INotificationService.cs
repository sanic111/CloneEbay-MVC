using BusinessObjects.DTOs;
using BusinessObjects.Models;

namespace Services;

/// <summary>System notifications: orders, promotions, feedback. Owner: Member 5.</summary>
public interface INotificationService
{
    List<Notification> GetByUser(int userId);
    List<Notification> GetByUser(int userId, string? type, bool unreadOnly = false);
    int GetUnreadCount(int userId);
    ServiceResult MarkAsRead(int userId, int notificationId);
    ServiceResult MarkAllAsRead(int userId);
    void Push(int userId, string type, string title, string? content);
    void PushOnce(int userId, string type, string title, string? content);
    void SyncPromotions(int userId);
}
