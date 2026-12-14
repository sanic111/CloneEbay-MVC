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
    public List<Order> GetAll() => OrderDAO.Instance.GetAll();
    public Order? GetById(int id) => OrderDAO.Instance.GetById(id);
    public Order Add(Order entity) => OrderDAO.Instance.Add(entity);
    public bool Update(Order entity) => OrderDAO.Instance.Update(entity);
    public bool Delete(int id) => OrderDAO.Instance.Delete(id);
}
