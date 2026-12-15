using BusinessObjects.DTOs;
using BusinessObjects.Models;
using Repositories;

namespace Services;

/// <summary>Buyer return requests. Owner: Member 4.
/// Rules: controllers call this service only; this service calls repositories only (never DbContext).</summary>
public class ReturnRequestService : IReturnRequestService
{
    private readonly IReturnRequestRepository _returnRequestRepository;

    public ReturnRequestService(IReturnRequestRepository returnRequestRepository)
    {
        _returnRequestRepository = returnRequestRepository;
    }

    public ServiceResult Create(int userId, int orderId, string reason)
        => throw new NotImplementedException("TODO (Member 4): implement Create");

    public List<ReturnRequest> GetByUser(int userId)
        => throw new NotImplementedException("TODO (Member 4): implement GetByUser");
}
