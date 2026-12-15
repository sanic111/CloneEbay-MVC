using BusinessObjects.Models;
using DataAccessLayer;

namespace Repositories;

public class FeedbackRepository : IFeedbackRepository
{
    public List<Feedback> GetAll() => FeedbackDAO.Instance.GetAll();
    public Feedback? GetById(int id) => FeedbackDAO.Instance.GetById(id);
    public Feedback Add(Feedback entity) => FeedbackDAO.Instance.Add(entity);
    public bool Update(Feedback entity) => FeedbackDAO.Instance.Update(entity);
    public bool Delete(int id) => FeedbackDAO.Instance.Delete(id);
}
