using BusinessObjects.Constants;
using CloneEbay.Web.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CloneEbay.Web.Areas.Seller.Controllers;

/// <summary>SKELETON - owner: Group 2 (Seller). Replace the Todo view with real actions / views.</summary>
[Area("Seller")]
[Authorize(Roles = Roles.Seller)]
public class ReviewsController : Controller
{
    public IActionResult Index()
    {
        return View("~/Views/Shared/Todo.cshtml", new TodoViewModel
        {
            Title = "Product reviews",
            Owner = "Group 2 (Seller)",
            Requirements = new List<string>
            {
            "See reviews of my products",
            "Reply to a review"
            },
            Hints = new List<string>
            {
            "Repository + DAO: Repositories/ReviewRepository.cs, DataAccessLayer/ReviewDAO.cs"
            }
        });
    }
}
