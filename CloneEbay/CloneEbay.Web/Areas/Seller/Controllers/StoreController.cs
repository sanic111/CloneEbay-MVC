using BusinessObjects.Constants;
using CloneEbay.Web.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CloneEbay.Web.Areas.Seller.Controllers;

/// <summary>SKELETON - owner: Group 2 (Seller). Replace the Todo view with real actions / views.</summary>
[Area("Seller")]
[Authorize(Roles = Roles.Seller)]
public class StoreController : Controller
{
    public IActionResult Index()
    {
        return View("~/Views/Shared/Todo.cshtml", new TodoViewModel
        {
            Title = "Store profile",
            Owner = "Group 2 (Seller)",
            Requirements = new List<string>
            {
            "Store name, banner, description"
            },
            Hints = new List<string>
            {
            "Service: Services/Skeleton/IStoreService.cs (already registered in DependencyInjection.cs)",
            "Repository + DAO: Repositories/StoreRepository.cs, DataAccessLayer/StoreDAO.cs"
            }
        });
    }
}
