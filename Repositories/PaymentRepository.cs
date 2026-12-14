using BusinessObjects.Models;
using DataAccessLayer;

namespace Repositories;

public class PaymentRepository : IPaymentRepository
{
    public Payment? GetByOrderId(int orderId) => PaymentDAO.Instance.GetByOrderId(orderId);
    public List<Payment> GetByUserId(int userId) => PaymentDAO.Instance.GetByUserId(userId);
    public List<Payment> GetAll() => PaymentDAO.Instance.GetAll();
    public Payment? GetById(int id) => PaymentDAO.Instance.GetById(id);
    public Payment Add(Payment entity) => PaymentDAO.Instance.Add(entity);
    public bool Update(Payment entity) => PaymentDAO.Instance.Update(entity);
    public bool Delete(int id) => PaymentDAO.Instance.Delete(id);
}
