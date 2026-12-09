using BusinessObjects.DTOs;
using BusinessObjects.Models;

namespace Services;

/// <summary>Disputes about orders: create, list, resolve. Owner: Group 5 (Interaction).</summary>
public interface IDisputeService
{
    ServiceResult Create(int raisedBy, int orderId, string description);
    List<Dispute> GetByUser(int userId);
    List<Dispute> GetAll();
    ServiceResult Resolve(int disputeId, string status, string resolution);
}
