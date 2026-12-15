using BusinessObjects.DTOs;
using BusinessObjects.Models;

namespace Services;

/// <summary>System notifications: orders, promotions, feedback. Owner: Member 5.</summary>
public interface INotificationService
{
    List<Notification> GetByUser(int userId);
    ServiceResult MarkAsRead(int userId, int notificationId);
    void Push(int userId, string type, string title, string? content);
}
