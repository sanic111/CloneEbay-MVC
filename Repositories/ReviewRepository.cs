using BusinessObjects.Models;
using DataAccessLayer;

namespace Repositories;

public class ReviewRepository : IReviewRepository
{
    public List<Review> GetAll() => ReviewDAO.Instance.GetAll();
    public Review? GetById(int id) => ReviewDAO.Instance.GetById(id);
    public Review Add(Review entity) => ReviewDAO.Instance.Add(entity);
    public bool Update(Review entity) => ReviewDAO.Instance.Update(entity);
    public bool Delete(int id) => ReviewDAO.Instance.Delete(id);
}
