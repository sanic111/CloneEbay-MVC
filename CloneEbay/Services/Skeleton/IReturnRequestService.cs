using BusinessObjects.DTOs;
using BusinessObjects.Models;

namespace Services;

/// <summary>Buyer return requests. Owner: Member 4.</summary>
public interface IReturnRequestService
{
    ServiceResult Create(int userId, int orderId, string reason);
    List<ReturnRequest> GetByUser(int userId);
}
