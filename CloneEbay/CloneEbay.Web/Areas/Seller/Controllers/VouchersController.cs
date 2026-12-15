using BusinessObjects.Constants;
using CloneEbay.Web.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CloneEbay.Web.Areas.Seller.Controllers;

/// <summary>SKELETON - owner: Group 2 (Seller). Replace the Todo view with real actions / views.</summary>
[Area("Seller")]
[Authorize(Roles = Roles.Seller)]
public class VouchersController : Controller
{
    public IActionResult Index()
    {
        return View("~/Views/Shared/Todo.cshtml", new TodoViewModel
        {
            Title = "Vouchers",
            Owner = "Group 2 (Seller)",
            Requirements = new List<string>
            {
            "Create coupons for specific products"
            },
            Hints = new List<string>
            {
            "Service: Services/Skeleton/ICouponService.cs (already registered in DependencyInjection.cs)"
            }
        });
    }
}
