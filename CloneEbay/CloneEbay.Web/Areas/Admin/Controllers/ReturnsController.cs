using BusinessObjects.Constants;
using CloneEbay.Web.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CloneEbay.Web.Areas.Admin.Controllers;

/// <summary>SKELETON - owner: Group 3 (Admin). Replace the Todo view with real actions / views.</summary>
[Area("Admin")]
[Authorize(Roles = Roles.Admin)]
public class ReturnsController : Controller
{
    public IActionResult Index()
    {
        return View("~/Views/Shared/Todo.cshtml", new TodoViewModel
        {
            Title = "Return requests",
            Owner = "Group 3 (Admin)",
            Requirements = new List<string>
            {
            "Approve or reject return requests"
            },
            Hints = new List<string>
            {
            "Service: Services/Skeleton/IReturnRequestService.cs (already registered in DependencyInjection.cs)"
            }
        });
    }
}
