using BusinessObjects.Constants;
using CloneEbay.Web.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CloneEbay.Web.Areas.Admin.Controllers;

/// <summary>SKELETON - owner: Group 3 (Admin). Replace the Todo view with real actions / views.</summary>
[Area("Admin")]
[Authorize(Roles = Roles.Admin)]
public class ProductsController : Controller
{
    public IActionResult Index()
    {
        return View("~/Views/Shared/Todo.cshtml", new TodoViewModel
        {
            Title = "Products",
            Owner = "Group 3 (Admin)",
            Requirements = new List<string>
            {
            "Hide or delete products that violate the rules (Product.IsActive)"
            },
            Hints = new List<string>
            {
            "Repository + DAO: Repositories/ProductRepository.cs, DataAccessLayer/ProductDAO.cs"
            }
        });
    }
}
