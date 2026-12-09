using BusinessObjects.Constants;
using CloneEbay.Web.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CloneEbay.Web.Controllers;

/// <summary>SKELETON - owner: Member 4. Replace the Todo view with real actions / views.</summary>
[Authorize]
public class ReturnsController : Controller
{
    public IActionResult Index()
    {
        return View("~/Views/Shared/Todo.cshtml", new TodoViewModel
        {
            Title = "Return requests",
            Owner = "Member 4",
            Requirements = new List<string>
            {
            "Send a return request for a delivered order",
            "List my return requests and their status"
            },
            Hints = new List<string>
            {
            "Service: Services/Skeleton/IReturnRequestService.cs (already registered in DependencyInjection.cs)",
            "Repository + DAO: Repositories/ReturnRequestRepository.cs, DataAccessLayer/ReturnRequestDAO.cs"
            }
        });
    }
}
