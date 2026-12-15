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
}
