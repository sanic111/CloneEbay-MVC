using CloneEbay.Web.Helpers;
using CloneEbay.Web.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Services;

namespace CloneEbay.Web.Controllers;

/// <summary>Member 5: system notifications for orders, promotions, and feedback.</summary>
[Authorize]
public class NotificationsController : Controller
{
    private readonly INotificationService _notifications;

    public NotificationsController(INotificationService notifications)
    {
        _notifications = notifications;
    }

    [HttpGet]
    public IActionResult Index(string? type = null, bool unreadOnly = false)
    {
        var userId = User.GetUserId();
        if (userId <= 0) return Challenge();

        _notifications.SyncPromotions(userId);

        var items = _notifications.GetByUser(userId, type, unreadOnly);
        var allCount = _notifications.GetByUser(userId).Count;
        var unreadCount = _notifications.GetUnreadCount(userId);

        return View(new NotificationIndexViewModel
        {
            Notifications = items,
            ActiveType = string.IsNullOrWhiteSpace(type) ? null : type.Trim(),
            UnreadOnly = unreadOnly,
            UnreadCount = unreadCount,
            TotalCount = allCount
        });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult MarkAsRead(int id, string? type = null, bool unreadOnly = false)
    {
        var userId = User.GetUserId();
        if (userId <= 0) return Challenge();

        var result = _notifications.MarkAsRead(userId, id);
        if (!result.Success)
            TempData["Error"] = result.Message;

        return RedirectToAction(nameof(Index), new { type, unreadOnly });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult MarkAllAsRead(string? type = null, bool unreadOnly = false)
    {
        var userId = User.GetUserId();
        if (userId <= 0) return Challenge();

        var result = _notifications.MarkAllAsRead(userId);
        TempData[result.Success ? "Success" : "Error"] = result.Message;

        return RedirectToAction(nameof(Index), new { type, unreadOnly });
    }

    [HttpGet]
    [ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
    public IActionResult UnreadCount()
    {
        var userId = User.GetUserId();
        if (userId <= 0) return Json(0);
        return Json(_notifications.GetUnreadCount(userId));
    }
}
