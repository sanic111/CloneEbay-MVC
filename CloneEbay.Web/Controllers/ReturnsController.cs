using CloneEbay.Web.Helpers;
using CloneEbay.Web.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Services;

namespace CloneEbay.Web.Controllers;

/// <summary>Buyer return requests for delivered orders (Member 4).</summary>
[Authorize]
public class ReturnsController : Controller
{
    private readonly IReturnRequestService _returnService;
    private readonly IOrderService _orderService;

    public ReturnsController(IReturnRequestService returnService, IOrderService orderService)
    {
        _returnService = returnService;
        _orderService = orderService;
    }

    [HttpGet]
    public IActionResult Index()
    {
        var userId = User.GetUserId();
        if (userId <= 0) return Challenge();

        var requests = _returnService.GetByUser(userId);
        var requestedOrderIds = requests.Where(r => r.OrderId.HasValue).Select(r => r.OrderId!.Value).ToHashSet();
        var eligible = _orderService.GetOrderHistory(userId)
            .Where(o => string.Equals(o.Status, "Delivered", StringComparison.OrdinalIgnoreCase) && !requestedOrderIds.Contains(o.Id))
            .ToList();

        return View(new ReturnIndexViewModel
        {
            ReturnRequests = requests,
            EligibleOrders = eligible
        });
    }

    [HttpGet]
    public IActionResult Create(int? orderId = null)
    {
        var userId = User.GetUserId();
        if (userId <= 0) return Challenge();

        var vm = new CreateReturnViewModel
        {
            OrderId = orderId ?? 0,
            EligibleOrders = GetEligibleOrders(userId)
        };
        return View(vm);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Create(CreateReturnViewModel model)
    {
        var userId = User.GetUserId();
        if (userId <= 0) return Challenge();

        if (!ModelState.IsValid)
        {
            model.EligibleOrders = GetEligibleOrders(userId);
            return View(model);
        }

        var result = _returnService.Create(userId, model.OrderId, model.Reason);
        if (!result.Success)
        {
            ModelState.AddModelError(string.Empty, result.Message);
            model.EligibleOrders = GetEligibleOrders(userId);
            return View(model);
        }

        TempData["Success"] = result.Message;
        return RedirectToAction(nameof(Index));
    }

    private List<BusinessObjects.Models.Order> GetEligibleOrders(int userId)
    {
        var requestedIds = _returnService.GetByUser(userId)
            .Where(r => r.OrderId.HasValue)
            .Select(r => r.OrderId!.Value)
            .ToHashSet();

        return _orderService.GetOrderHistory(userId)
            .Where(o => string.Equals(o.Status, "Delivered", StringComparison.OrdinalIgnoreCase) && !requestedIds.Contains(o.Id))
            .ToList();
    }
}
