using BusinessObjects.DTOs;
using BusinessObjects.Models;
using Repositories;

namespace Services;

/// <summary>System notifications: orders, promotions, feedback. Owner: Member 5.
/// Rules: controllers call this service only; this service calls repositories only (never DbContext).</summary>
public class NotificationService : INotificationService
{
    private readonly INotificationRepository _notificationRepository;

    public NotificationService(INotificationRepository notificationRepository)
    {
        _notificationRepository = notificationRepository;
    }

    public List<Notification> GetByUser(int userId)
        => throw new NotImplementedException("TODO (Member 5): implement GetByUser");

    public ServiceResult MarkAsRead(int userId, int notificationId)
        => throw new NotImplementedException("TODO (Member 5): implement MarkAsRead");

    public void Push(int userId, string type, string title, string? content)
        => throw new NotImplementedException("TODO (Member 5): implement Push");
}
