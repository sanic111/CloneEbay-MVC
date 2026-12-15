using BusinessObjects.Models;
using BusinessObjects.DTOs;
using DataAccessLayer;

namespace Repositories;

public class OrderRepository : IOrderRepository
{
    public CartLine? QuoteSpecial(int buyerId, int productId, string purchaseType, int? offerId)
        => OrderDAO.Instance.QuoteSpecial(buyerId, productId, purchaseType, offerId);
    public (Order? Order, string Error) CreatePending(int? buyerId, PlaceOrderRequest request, bool useCurrentCart = false)
        => OrderDAO.Instance.CreatePending(buyerId, request, useCurrentCart);
    public List<Order> GetByBuyer(int buyerId) => OrderDAO.Instance.GetByBuyer(buyerId);
    public Order? GetByIdForBuyer(int orderId, int buyerId) => OrderDAO.Instance.GetByIdForBuyer(orderId, buyerId);
    public Order? GetByIdForGuest(int orderId, Guid checkoutRequestId) => OrderDAO.Instance.GetByIdForGuest(orderId, checkoutRequestId);
    public bool UpdateStatus(int orderId, string status) => OrderDAO.Instance.UpdateStatus(orderId, status);
    public (bool Success, string Error) CancelPending(int orderId, int buyerId) => OrderDAO.Instance.CancelPending(orderId, buyerId);
    public (bool Success, string Error) MarkDelivered(int orderId, int buyerId) => OrderDAO.Instance.MarkDelivered(orderId, buyerId);
    public List<Order> GetAll() => OrderDAO.Instance.GetAll();
    public Order? GetById(int id) => OrderDAO.Instance.GetById(id);
    public Order Add(Order entity) => OrderDAO.Instance.Add(entity);
    public bool Update(Order entity) => OrderDAO.Instance.Update(entity);
    public bool Delete(int id) => OrderDAO.Instance.Delete(id);
}
