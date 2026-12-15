using BusinessObjects.Models;

namespace Repositories;

public interface INotificationRepository : IBaseRepository<Notification>
{
    List<Notification> GetByUser(int userId, string? type = null, bool unreadOnly = false, int take = 100);
    int GetUnreadCount(int userId);
    bool MarkAsRead(int userId, int notificationId);
    int MarkAllAsRead(int userId);
    bool ExistsByTitle(int userId, string type, string title);
}
