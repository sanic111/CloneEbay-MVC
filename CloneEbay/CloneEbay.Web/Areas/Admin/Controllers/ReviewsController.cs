using BusinessObjects.Constants;
using CloneEbay.Web.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CloneEbay.Web.Areas.Admin.Controllers;

/// <summary>SKELETON - owner: Group 3 (Admin). Replace the Todo view with real actions / views.</summary>
[Area("Admin")]
[Authorize(Roles = Roles.Admin)]
public class ReviewsController : Controller
{
    public IActionResult Index()
    {
        return View("~/Views/Shared/Todo.cshtml", new TodoViewModel
        {
            Title = "Reviews and feedback monitoring",
            Owner = "Group 3 (Admin)",
            Requirements = new List<string>
            {
            "Monitor reviews and feedback"
            },
            Hints = new List<string>
            {
            "Repository + DAO: Repositories/ReviewRepository.cs, DataAccessLayer/ReviewDAO.cs",
            "Repository + DAO: Repositories/FeedbackRepository.cs, DataAccessLayer/FeedbackDAO.cs"
            }
        });
    }
}
