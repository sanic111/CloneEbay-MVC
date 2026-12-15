using BusinessObjects.Constants;
using CloneEbay.Web.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CloneEbay.Web.Controllers;

/// <summary>SKELETON - owner: Member 5. Replace the Todo view with real actions / views.</summary>
[Authorize]
public class CouponsController : Controller
{
    public IActionResult Index()
    {
        return View("~/Views/Shared/Todo.cshtml", new TodoViewModel
        {
            Title = "Coupons",
            Owner = "Member 5",
            Requirements = new List<string>
            {
            "Enter / validate a coupon code (date range, max usage, product)",
            "Apply the discount in checkout"
            },
            Hints = new List<string>
            {
            "Service: Services/Skeleton/ICouponService.cs (already registered in DependencyInjection.cs)",
            "Repository + DAO: Repositories/CouponRepository.cs, DataAccessLayer/CouponDAO.cs"
            }
        });
    }
}
