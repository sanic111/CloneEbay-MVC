using CloneEbay.Web.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CloneEbay.Web.Controllers;

/// <summary>
/// SKELETON - owner: Member 3. Anonymous visitors keep a local cart (browser localStorage); after login it is
/// merged into the server cart (ICartService.MergeLocalCart). The "Add to cart" button of the product page
/// already posts to Add().
/// </summary>
[AllowAnonymous]
public class CartController : Controller
{
    public IActionResult Index()
    {
        return View("~/Views/Shared/Todo.cshtml", new TodoViewModel
        {
            Title = "Shopping cart",
            Owner = "Member 3",
            Requirements = new List<string>
            {
                "Add product to cart (local cart for guests, server cart for logged in users)",
                "Change quantity / remove item, show line totals",
                "Merge the local cart into the server cart after login"
            },
            Hints = new List<string>
            {
                "Service: Services/Skeleton/ICartService.cs (already registered in DependencyInjection.cs)",
                "Repository + DAO: Repositories/CartItemRepository.cs, DataAccessLayer/CartItemDAO.cs",
                "Table CartItem is created by database/02_buyer_extensions.sql"
            }
        });
    }

    [HttpPost]
    public IActionResult Add(int productId, int quantity = 1, string? returnUrl = null)
    {
        // TODO (Member 3): call ICartService.AddItem(...) or store the item in the local cart.
        TempData["Info"] = "Cart is not implemented yet (Member 3). Product #" + productId + " was not added.";

        if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl)) return LocalRedirect(returnUrl);
        return RedirectToAction("Details", "Products", new { id = productId });
    }
}
