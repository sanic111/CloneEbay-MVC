using BusinessObjects.Constants;
using CloneEbay.Web.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CloneEbay.Web.Areas.Admin.Controllers;

/// <summary>SKELETON - owner: Group 3 (Admin). Replace the Todo view with real actions / views.</summary>
[Area("Admin")]
[Authorize(Roles = Roles.Admin)]
public class DisputesController : Controller
{
    public IActionResult Index()
    {
        return View("~/Views/Shared/Todo.cshtml", new TodoViewModel
        {
            Title = "Disputes",
            Owner = "Group 3 (Admin)",
            Requirements = new List<string>
            {
            "Approve / assign / resolve disputes"
            },
            Hints = new List<string>
            {
            "Service: Services/Skeleton/IDisputeService.cs (already registered in DependencyInjection.cs)"
            }
        });
    }
}
