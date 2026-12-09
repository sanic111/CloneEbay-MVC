using BusinessObjects.Constants;
using CloneEbay.Web.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CloneEbay.Web.Areas.Seller.Controllers;

/// <summary>SKELETON - owner: Group 2 (Seller). Replace the Todo view with real actions / views.</summary>
[Area("Seller")]
[Authorize(Roles = Roles.Seller)]
public class ProductsController : Controller
{
    public IActionResult Index()
    {
        return View("~/Views/Shared/Todo.cshtml", new TodoViewModel
        {
            Title = "My products",
            Owner = "Group 2 (Seller)",
            Requirements = new List<string>
            {
            "Create product (form + image upload) - verified sellers only",
            "Edit / hide / delete",
            "Rate limit publishing (anti spam)"
            },
            Hints = new List<string>
            {
            "Service: Services/Skeleton/ISellerProductService.cs (already registered in DependencyInjection.cs)",
            "Repository + DAO: Repositories/ProductRepository.cs, DataAccessLayer/ProductDAO.cs"
            }
        });
    }
}
