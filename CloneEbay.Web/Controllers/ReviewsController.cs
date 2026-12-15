using BusinessObjects.Constants;
using CloneEbay.Web.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CloneEbay.Web.Controllers;

/// <summary>SKELETON - owner: Member 5. Replace the Todo view with real actions / views.</summary>
[Authorize]
public class ReviewsController : Controller
{
    public IActionResult Index()
    {
        return View("~/Views/Shared/Todo.cshtml", new TodoViewModel
        {
            Title = "My reviews",
            Owner = "Member 5",
            Requirements = new List<string>
            {
            "Write a review (stars + comment) for a received order item",
            "Update the product average rating"
            },
            Hints = new List<string>
            {
            "Service: Services/Skeleton/IReviewService.cs (already registered in DependencyInjection.cs)",
            "Repository + DAO: Repositories/ReviewRepository.cs, DataAccessLayer/ReviewDAO.cs",
            "Display of reviews already exists in Products/Details (Member 2)"
            }
        });
    }
}
