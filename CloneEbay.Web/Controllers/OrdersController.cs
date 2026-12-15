using CloneEbay.Web.Helpers;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Services;

namespace CloneEbay.Web.Controllers;

/// <summary>Order history and order details for the signed-in buyer (Member 4).</summary>
[Authorize]
public class OrdersController : Controller
{
    private readonly IOrderService _orderService;

    public OrdersController(IOrderService orderService)
    {
        _orderService = orderService;
    }

    [HttpGet]
    public IActionResult Index()
    {
        var userId = User.GetUserId();
        if (userId <= 0) return Challenge();

        var orders = _orderService.GetOrderHistory(userId);
        return View(orders);
    }

    [HttpGet]
    public IActionResult Details(int id)
    {
        var userId = User.GetUserId();
        if (userId <= 0) return Challenge();
        if (id <= 0) return BadRequest();

        var detail = _orderService.GetOrderFullDetail(userId, id);
        if (detail == null) return NotFound();

        return View(detail);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Cancel(int id)
    {
        var userId = User.GetUserId();
        if (userId <= 0) return Challenge();

        var result = _orderService.CancelPendingOrder(userId, id);
        TempData[result.Success ? "Success" : "Error"] = result.Message;
        return RedirectToAction(nameof(Details), new { id });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult ConfirmDelivery(int id)
    {
        var userId = User.GetUserId();
        if (userId <= 0) return Challenge();

        var result = _orderService.ConfirmDelivery(userId, id);
        TempData[result.Success ? "Success" : "Error"] = result.Message;
        return RedirectToAction(nameof(Details), new { id });
    }
}
