using BusinessObjects.Constants;
using CloneEbay.Web.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CloneEbay.Web.Areas.Seller.Controllers;

/// <summary>SKELETON - owner: Group 2 (Seller). Replace the Todo view with real actions / views.</summary>
[Area("Seller")]
[Authorize(Roles = Roles.Seller)]
public class OrdersController : Controller
{
    public IActionResult Index()
    {
        return View("~/Views/Shared/Todo.cshtml", new TodoViewModel
        {
            Title = "Orders to fulfil",
            Owner = "Group 2 (Seller)",
            Requirements = new List<string>
            {
            "Confirm order",
            "Print shipping label (simulated)",
            "Mark delivered / failed"
            },
            Hints = new List<string>
            {
            "Service: Services/Skeleton/ISellerOrderService.cs (already registered in DependencyInjection.cs)"
            }
        });
    }
}
