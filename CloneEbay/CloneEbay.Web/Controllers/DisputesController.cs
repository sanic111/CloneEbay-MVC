using BusinessObjects.Constants;
using CloneEbay.Web.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CloneEbay.Web.Controllers;

/// <summary>SKELETON - owner: Group 5 (Interaction). Replace the Todo view with real actions / views.</summary>
[Authorize(Roles = Roles.BuyerOrSeller)]
public class DisputesController : Controller
{
    public IActionResult Index()
    {
        return View("~/Views/Shared/Todo.cshtml", new TodoViewModel
        {
            Title = "My disputes",
            Owner = "Group 5 (Interaction)",
            Requirements = new List<string>
            {
            "Submit a dispute for an order (reason + description)",
            "List disputes I sent"
            },
            Hints = new List<string>
            {
            "Service: Services/Skeleton/IDisputeService.cs (already registered in DependencyInjection.cs)",
            "Repository + DAO: Repositories/DisputeRepository.cs, DataAccessLayer/DisputeDAO.cs"
            }
        });
    }
}
