using BusinessObjects.Models;
using DataAccessLayer;

namespace Repositories;

public class NotificationRepository : INotificationRepository
{
    public List<Notification> GetAll() => NotificationDAO.Instance.GetAll();
    public Notification? GetById(int id) => NotificationDAO.Instance.GetById(id);
    public Notification Add(Notification entity) => NotificationDAO.Instance.Add(entity);
    public bool Update(Notification entity) => NotificationDAO.Instance.Update(entity);
    public bool Delete(int id) => NotificationDAO.Instance.Delete(id);

    public List<Notification> GetByUser(int userId, string? type = null, bool unreadOnly = false, int take = 100)
        => NotificationDAO.Instance.GetByUser(userId, type, unreadOnly, take);
    public int GetUnreadCount(int userId) => NotificationDAO.Instance.GetUnreadCount(userId);
    public bool MarkAsRead(int userId, int notificationId) => NotificationDAO.Instance.MarkAsRead(userId, notificationId);
    public int MarkAllAsRead(int userId) => NotificationDAO.Instance.MarkAllAsRead(userId);
    public bool ExistsByTitle(int userId, string type, string title) => NotificationDAO.Instance.ExistsByTitle(userId, type, title);
}
