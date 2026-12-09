using BusinessObjects.Constants;
using CloneEbay.Web.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CloneEbay.Web.Controllers;

/// <summary>SKELETON - owner: Member 4. Replace the Todo view with real actions / views.</summary>
[Authorize]
public class OrdersController : Controller
{
    public IActionResult Index()
    {
        return View("~/Views/Shared/Todo.cshtml", new TodoViewModel
        {
            Title = "My orders",
            Owner = "Member 4",
            Requirements = new List<string>
            {
            "Order history with status",
            "Order detail (items, address, payment, shipping / tracking)"
            },
            Hints = new List<string>
            {
            "Service: Services/Skeleton/IOrderService.cs (already registered in DependencyInjection.cs)",
            "Repository + DAO: Repositories/OrderRepository.cs, DataAccessLayer/OrderDAO.cs",
            "Repository + DAO: Repositories/ShippingInfoRepository.cs, DataAccessLayer/ShippingInfoDAO.cs"
            }
        });
    }
}
