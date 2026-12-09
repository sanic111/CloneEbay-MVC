using BusinessObjects.Constants;
using CloneEbay.Web.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CloneEbay.Web.Areas.Admin.Controllers;

/// <summary>SKELETON - owner: Group 3 (Admin). Replace the Todo view with real actions / views.</summary>
[Area("Admin")]
[Authorize(Roles = Roles.Admin)]
public class DashboardController : Controller
{
    public IActionResult Index()
    {
        return View("~/Views/Shared/Todo.cshtml", new TodoViewModel
        {
            Title = "Admin dashboard",
            Owner = "Group 3 (Admin)",
            Requirements = new List<string>
            {
            "Number of users, products, orders"
            },
            Hints = new List<string>
            {
            "Service: Services/Skeleton/IAdminDashboardService.cs (already registered in DependencyInjection.cs)",
            "Admin panel only from internal IP or with 2FA (see docs/TASKS.md)"
            }
        });
    }
}
