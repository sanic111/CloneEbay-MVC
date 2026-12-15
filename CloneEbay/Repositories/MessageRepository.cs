using BusinessObjects.Models;
using DataAccessLayer;

namespace Repositories;

public class MessageRepository : IMessageRepository
{
    public List<Message> GetAll() => MessageDAO.Instance.GetAll();
    public Message? GetById(int id) => MessageDAO.Instance.GetById(id);
    public Message Add(Message entity) => MessageDAO.Instance.Add(entity);
    public bool Update(Message entity) => MessageDAO.Instance.Update(entity);
    public bool Delete(int id) => MessageDAO.Instance.Delete(id);
}
