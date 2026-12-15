using BusinessObjects.DTOs;
using BusinessObjects.Models;
using Repositories;

namespace Services;

/// <summary>Buyer return requests. Owner: Member 4.
/// Rules: controllers call this service only; this service calls repositories only (never DbContext).</summary>
public class ReturnRequestService : IReturnRequestService
{
    private readonly IReturnRequestRepository _returnRequestRepository;
    private readonly IOrderRepository _orderRepository;
    private readonly INotificationService? _notificationService;

    public ReturnRequestService(
        IReturnRequestRepository returnRequestRepository,
        IOrderRepository orderRepository,
        INotificationService? notificationService = null)
    {
        _returnRequestRepository = returnRequestRepository;
        _orderRepository = orderRepository;
        _notificationService = notificationService;
    }

    public ServiceResult Create(int userId, int orderId, string reason)
    {
        if (userId <= 0 || orderId <= 0)
            return ServiceResult.Fail("Invalid order or user.");

        var trimmed = reason?.Trim() ?? "";
        if (trimmed.Length < 5)
            return ServiceResult.Fail("Please provide a return reason (at least 5 characters).");
        if (trimmed.Length > 1000)
            return ServiceResult.Fail("Return reason must be 1000 characters or fewer.");

        var order = _orderRepository.GetByIdForBuyer(orderId, userId);
        if (order == null)
            return ServiceResult.Fail("Order not found.");

        if (!string.Equals(order.Status, "Delivered", StringComparison.OrdinalIgnoreCase))
            return ServiceResult.Fail("Return requests are only allowed for delivered orders.");

        if (_returnRequestRepository.ExistsForOrder(orderId, userId))
            return ServiceResult.Fail("You have already submitted a return request for this order.");

        _returnRequestRepository.Add(new ReturnRequest
        {
            OrderId = orderId,
            UserId = userId,
            Reason = trimmed,
            Status = "Pending",
            CreatedAt = DateTime.UtcNow
        });

        _notificationService?.PushOnce(
            userId,
            NotificationTypes.Order,
            $"Return request submitted for Order #{orderId}",
            $"Your return request for Order #{orderId} has been received and is pending review.");

        return ServiceResult.Ok("Return request submitted.");
    }

    public List<ReturnRequest> GetByUser(int userId)
        => userId <= 0 ? new List<ReturnRequest>() : _returnRequestRepository.GetByUser(userId);
}
