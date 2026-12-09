using BusinessObjects.Constants;
using CloneEbay.Web.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CloneEbay.Web.Areas.Seller.Controllers;

/// <summary>SKELETON - owner: Group 2 (Seller). Replace the Todo view with real actions / views.</summary>
[Area("Seller")]
[Authorize(Roles = Roles.Seller)]
public class FeedbackController : Controller
{
    public IActionResult Index()
    {
        return View("~/Views/Shared/Todo.cshtml", new TodoViewModel
        {
            Title = "Reputation",
            Owner = "Group 2 (Seller)",
            Requirements = new List<string>
            {
            "Reputation score from positive feedback"
            },
            Hints = new List<string>
            {
            "Service: Services/Skeleton/IFeedbackService.cs (already registered in DependencyInjection.cs)"
            }
        });
    }
}
