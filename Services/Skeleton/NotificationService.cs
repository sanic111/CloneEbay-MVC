using BusinessObjects.DTOs;
using BusinessObjects.Models;
using Repositories;

namespace Services;

/// <summary>System notifications: orders, promotions, feedback. Owner: Member 5.
/// Rules: controllers call this service only; this service calls repositories only (never DbContext).</summary>
public class NotificationService : INotificationService
{
    private readonly INotificationRepository _notificationRepository;
    private readonly ICouponRepository? _couponRepository;

    public NotificationService(
        INotificationRepository notificationRepository,
        ICouponRepository? couponRepository = null)
    {
        _notificationRepository = notificationRepository;
        _couponRepository = couponRepository;
    }

    public List<Notification> GetByUser(int userId)
        => GetByUser(userId, null, false);

    public List<Notification> GetByUser(int userId, string? type, bool unreadOnly = false)
    {
        if (userId <= 0) return new List<Notification>();
        var normalizedType = NormalizeFilterType(type);
        return _notificationRepository.GetByUser(userId, normalizedType, unreadOnly);
    }

    public int GetUnreadCount(int userId)
        => userId <= 0 ? 0 : _notificationRepository.GetUnreadCount(userId);

    public ServiceResult MarkAsRead(int userId, int notificationId)
    {
        if (userId <= 0 || notificationId <= 0)
            return ServiceResult.Fail("Invalid notification request.");

        return _notificationRepository.MarkAsRead(userId, notificationId)
            ? ServiceResult.Ok("Notification marked as read.")
            : ServiceResult.Fail("Notification not found.");
    }

    public ServiceResult MarkAllAsRead(int userId)
    {
        if (userId <= 0)
            return ServiceResult.Fail("Invalid user.");

        var updated = _notificationRepository.MarkAllAsRead(userId);
        return ServiceResult.Ok(updated > 0
            ? $"Marked {updated} notification(s) as read."
            : "All notifications are already read.");
    }

    public void Push(int userId, string type, string title, string? content)
    {
        if (userId <= 0 || string.IsNullOrWhiteSpace(title)) return;

        var normalizedType = NormalizeType(type);
        var cleanTitle = Truncate(title.Trim(), 200);
        var cleanContent = string.IsNullOrWhiteSpace(content) ? null : Truncate(content.Trim(), 1000);

        _notificationRepository.Add(new Notification
        {
            UserId = userId,
            Type = normalizedType,
            Title = cleanTitle,
            Content = cleanContent,
            IsRead = false,
            CreatedAt = DateTime.UtcNow
        });
    }

    public void PushOnce(int userId, string type, string title, string? content)
    {
        if (userId <= 0 || string.IsNullOrWhiteSpace(title)) return;

        var normalizedType = NormalizeType(type);
        var cleanTitle = Truncate(title.Trim(), 200);
        if (_notificationRepository.ExistsByTitle(userId, normalizedType, cleanTitle))
            return;

        Push(userId, normalizedType, cleanTitle, content);
    }

    public void SyncPromotions(int userId)
    {
        if (userId <= 0 || _couponRepository == null) return;

        var activeCoupons = _couponRepository.GetActiveSummaries(DateTime.UtcNow);
        foreach (var coupon in activeCoupons)
        {
            var title = $"Promo code {coupon.Code}: {coupon.DiscountPercent:0.##}% OFF";
            var scope = coupon.ProductId.HasValue
                ? $"for {coupon.ProductTitle ?? $"Product #{coupon.ProductId}"}"
                : "sitewide on eligible items";
            var expiry = coupon.EndDate.HasValue
                ? $" Valid until {coupon.EndDate.Value:dd/MM/yyyy}."
                : "";
            var content = $"Use code {coupon.Code} at checkout to save {coupon.DiscountPercent:0.##}% {scope}.{expiry}";
            PushOnce(userId, NotificationTypes.Promotion, title, content);
        }
    }

    private static string NormalizeType(string? type)
    {
        if (string.IsNullOrWhiteSpace(type)) return NotificationTypes.Order;
        var trimmed = type.Trim();
        if (string.Equals(trimmed, NotificationTypes.Promotion, StringComparison.OrdinalIgnoreCase))
            return NotificationTypes.Promotion;
        if (string.Equals(trimmed, NotificationTypes.Feedback, StringComparison.OrdinalIgnoreCase))
            return NotificationTypes.Feedback;
        return NotificationTypes.Order;
    }

    private static string? NormalizeFilterType(string? type)
    {
        if (string.IsNullOrWhiteSpace(type)) return null;
        return NotificationTypes.All.FirstOrDefault(t => string.Equals(t, type.Trim(), StringComparison.OrdinalIgnoreCase));
    }

    private static string Truncate(string value, int maxLength)
        => value.Length <= maxLength ? value : value.Substring(0, maxLength);
}
