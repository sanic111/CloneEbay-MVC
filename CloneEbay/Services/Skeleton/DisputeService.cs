using BusinessObjects.DTOs;
using BusinessObjects.Models;
using Repositories;

namespace Services;

/// <summary>Disputes about orders: create, list, resolve. Owner: Group 5 (Interaction).
/// Rules: controllers call this service only; this service calls repositories only (never DbContext).</summary>
public class DisputeService : IDisputeService
{
    private readonly IDisputeRepository _disputeRepository;

    public DisputeService(IDisputeRepository disputeRepository)
    {
        _disputeRepository = disputeRepository;
    }

    public ServiceResult Create(int raisedBy, int orderId, string description)
        => throw new NotImplementedException("TODO (Group 5 (Interaction)): implement Create");

    public List<Dispute> GetByUser(int userId)
        => throw new NotImplementedException("TODO (Group 5 (Interaction)): implement GetByUser");

    public List<Dispute> GetAll()
        => throw new NotImplementedException("TODO (Group 5 (Interaction)): implement GetAll");

    public ServiceResult Resolve(int disputeId, string status, string resolution)
        => throw new NotImplementedException("TODO (Group 5 (Interaction)): implement Resolve");
}
