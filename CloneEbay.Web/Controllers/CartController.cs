using BusinessObjects.DTOs;
using BusinessObjects.Models;
using CloneEbay.Web.Helpers;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Services;

namespace CloneEbay.Web.Controllers;

[AllowAnonymous]
[ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
public class CartController : Controller
{
    private readonly ICartService _cart;
    public CartController(ICartService cart) => _cart = cart;
    public IActionResult Index() => View();

    [HttpPost]
    public IActionResult Add(int productId, int quantity = 1, string? returnUrl = null)
    {
        if (!ModelState.IsValid) return BadRequest();
        if (User.GetUserId() <= 0)
        {
            // Guest writes localStorage via cart.js; this action validates their proposed quantity.
            var line = _cart.Quote(new() { new CartInput { ProductId = productId, Quantity = quantity } })[0];
            return Json(new { success = line.Available, message = line.Message });
        }
        var result = _cart.AddItem(User.GetUserId(), productId, quantity);
        if (Request.Headers["X-Requested-With"] == "XMLHttpRequest") return Json(result);
        TempData[result.Success ? "Success" : "Error"] = result.Message;
        if (Url.IsLocalUrl(returnUrl)) return LocalRedirect(returnUrl!);
        return RedirectToAction("Details", "Products", new { id = productId });
    }

    [HttpPost]
    public IActionResult Preview([FromBody] List<CartInput>? items, bool direct = false)
    {
        if (!ModelState.IsValid || items == null || items.Count > 100) return BadRequest();
        if (!direct && User.GetUserId() > 0)
            items = _cart.GetServerCart(User.GetUserId()).Select(x => new CartInput { ProductId = x.ProductId, Quantity = x.Quantity }).ToList();
        if (items.Any(x => x.ProductId <= 0 || x.Quantity <= 0)) return BadRequest();
        return Json(_cart.Quote(items));
    }

    [HttpPost]
    public IActionResult Update(int productId, int quantity)
    {
        if (User.GetUserId() <= 0) return Unauthorized();
        return Json(_cart.UpdateQuantity(User.GetUserId(), productId, quantity));
    }
    [HttpPost]
    public IActionResult Remove(int productId)
    {
        if (User.GetUserId() <= 0) return Unauthorized();
        return Json(_cart.RemoveItem(User.GetUserId(), productId));
    }
    [HttpPost]
    public IActionResult Merge([FromBody] List<CartInput>? items)
    {
        if (User.GetUserId() <= 0) return Unauthorized();
        if (!ModelState.IsValid || items == null || items.Count > 100) return BadRequest();
        return Json(_cart.MergeLocalCart(User.GetUserId(), items.Select(x => new CartItem { ProductId = x.ProductId, Quantity = x.Quantity }).ToList()));
    }
    [HttpGet]
    public IActionResult Contains(int productId) => Json(User.GetUserId() > 0 &&
        _cart.GetServerCart(User.GetUserId()).Any(x => x.ProductId == productId));

    [HttpGet]
    public IActionResult Count() => Json(User.GetUserId() > 0 ? _cart.GetServerCart(User.GetUserId()).Sum(x => (long)x.Quantity) : 0);
}
