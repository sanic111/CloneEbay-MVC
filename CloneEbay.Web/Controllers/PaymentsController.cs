using BusinessObjects.Constants;
using CloneEbay.Web.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CloneEbay.Web.Controllers;

/// <summary>SKELETON - owner: Member 4. Replace the Todo view with real actions / views.</summary>
[Authorize]
public class PaymentsController : Controller
{
    public IActionResult Index()
    {
        return View("~/Views/Shared/Todo.cshtml", new TodoViewModel
        {
            Title = "Payment",
            Owner = "Member 4",
            Requirements = new List<string>
            {
            "Pay an order by PayPal (simulated) or COD",
            "Payment must be confirmed in <= 2 seconds",
            "Log the transaction id of every payment"
            },
            Hints = new List<string>
            {
            "Service: Services/Skeleton/IPaymentService.cs (already registered in DependencyInjection.cs)",
            "Use the IPaymentGateway implementations in Services/Integration"
            }
        });
    }
}
