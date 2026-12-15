using BusinessObjects.Constants;
using CloneEbay.Web.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CloneEbay.Web.Controllers;

/// <summary>SKELETON - owner: Member 5. Replace the Todo view with real actions / views.</summary>
[Authorize]
public class NotificationsController : Controller
{
    public IActionResult Index()
    {
        return View("~/Views/Shared/Todo.cshtml", new TodoViewModel
        {
            Title = "Notifications",
            Owner = "Member 5",
            Requirements = new List<string>
            {
            "List order / promotion / feedback notifications",
            "Mark as read"
            },
            Hints = new List<string>
            {
            "Service: Services/Skeleton/INotificationService.cs (already registered in DependencyInjection.cs)",
            "Repository + DAO: Repositories/NotificationRepository.cs, DataAccessLayer/NotificationDAO.cs"
            }
        });
    }
}
