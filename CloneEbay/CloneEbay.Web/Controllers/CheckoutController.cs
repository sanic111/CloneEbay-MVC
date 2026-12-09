using BusinessObjects.Constants;
using CloneEbay.Web.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CloneEbay.Web.Controllers;

/// <summary>SKELETON - owner: Member 3. Replace the Todo view with real actions / views.</summary>
[Authorize]
public class CheckoutController : Controller
{
    public IActionResult Index()
    {
        return View("~/Views/Shared/Todo.cshtml", new TodoViewModel
        {
            Title = "Checkout / place order",
            Owner = "Member 3",
            Requirements = new List<string>
            {
            "Review the cart and choose a delivery address",
            "Apply a coupon code",
            "Create the new order (Order + OrderItem)",
            "Total = items - coupon discount"
            },
            Hints = new List<string>
            {
            "Service: Services/Skeleton/IOrderService.cs (already registered in DependencyInjection.cs)",
            "Repository + DAO: Repositories/OrderRepository.cs, DataAccessLayer/OrderDAO.cs",
            "Use ICouponService (Member 5) to validate the coupon"
            }
        });
    }
}
