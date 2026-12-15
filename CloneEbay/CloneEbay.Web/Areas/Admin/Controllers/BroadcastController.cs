using BusinessObjects.Constants;
using CloneEbay.Web.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CloneEbay.Web.Areas.Admin.Controllers;

/// <summary>SKELETON - owner: Group 3 (Admin). Replace the Todo view with real actions / views.</summary>
[Area("Admin")]
[Authorize(Roles = Roles.Admin)]
public class BroadcastController : Controller
{
    public IActionResult Index()
    {
        return View("~/Views/Shared/Todo.cshtml", new TodoViewModel
        {
            Title = "Broadcast",
            Owner = "Group 3 (Admin)",
            Requirements = new List<string>
            {
            "Send warning e-mail / notification to all users"
            },
            Hints = new List<string>
            {
            "Use IEmailService + INotificationService"
            }
        });
    }
}
