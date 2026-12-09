using BusinessObjects.Constants;
using CloneEbay.Web.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CloneEbay.Web.Areas.Seller.Controllers;

/// <summary>SKELETON - owner: Group 2 (Seller). Replace the Todo view with real actions / views.</summary>
[Area("Seller")]
[Authorize(Roles = Roles.Seller)]
public class InventoryController : Controller
{
    public IActionResult Index()
    {
        return View("~/Views/Shared/Todo.cshtml", new TodoViewModel
        {
            Title = "Inventory",
            Owner = "Group 2 (Seller)",
            Requirements = new List<string>
            {
            "Stock per product",
            "Low-stock indicator"
            },
            Hints = new List<string>
            {
            "Service: Services/Skeleton/IInventoryService.cs (already registered in DependencyInjection.cs)",
            "Repository + DAO: Repositories/InventoryRepository.cs, DataAccessLayer/InventoryDAO.cs"
            }
        });
    }
}
