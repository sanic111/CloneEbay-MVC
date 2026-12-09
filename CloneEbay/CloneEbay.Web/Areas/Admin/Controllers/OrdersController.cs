using BusinessObjects.Constants;
using CloneEbay.Web.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CloneEbay.Web.Areas.Admin.Controllers;

/// <summary>SKELETON - owner: Group 3 (Admin). Replace the Todo view with real actions / views.</summary>
[Area("Admin")]
[Authorize(Roles = Roles.Admin)]
public class OrdersController : Controller
{
    public IActionResult Index()
    {
        return View("~/Views/Shared/Todo.cshtml", new TodoViewModel
        {
            Title = "Orders",
            Owner = "Group 3 (Admin)",
            Requirements = new List<string>
            {
            "All orders of the system"
            },
            Hints = new List<string>
            {
            "Repository + DAO: Repositories/OrderRepository.cs, DataAccessLayer/OrderDAO.cs"
            }
        });
    }
}
