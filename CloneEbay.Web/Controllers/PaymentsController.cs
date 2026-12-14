using CloneEbay.Web.Helpers;
using CloneEbay.Web.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Services;

namespace CloneEbay.Web.Controllers;

/// <summary>Simulated PayPal / COD payment flow for pending buyer orders (Member 4).</summary>
[Authorize]
public class PaymentsController : Controller
{
    private readonly IPaymentService _paymentService;
    private readonly IOrderService _orderService;

    public PaymentsController(IPaymentService paymentService, IOrderService orderService)
    {
        _paymentService = paymentService;
        _orderService = orderService;
    }

    [HttpGet]
    public IActionResult Index(int? orderId = null)
    {
        var userId = User.GetUserId();
        if (userId <= 0) return Challenge();

        var orders = _orderService.GetOrderHistory(userId);
        var pendingOrders = orders
            .Where(o => string.Equals(o.Status, "Pending", StringComparison.OrdinalIgnoreCase))
            .ToList();

        var selectedOrder = orderId.HasValue
            ? _orderService.GetOrderDetail(userId, orderId.Value)
            : pendingOrders.FirstOrDefault();

        var vm = new PaymentPageViewModel
        {
            SelectedOrder = selectedOrder,
            PendingOrders = pendingOrders,
            PaymentHistory = _paymentService.GetByUser(userId)
        };
        return View(vm);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Pay(int orderId, string method)
    {
        var userId = User.GetUserId();
        if (userId <= 0) return Challenge();

        var result = _paymentService.Pay(orderId, userId, method);
        if (!result.Success)
        {
            TempData["Error"] = result.Message;
            return RedirectToAction(nameof(Index), new { orderId });
        }

        TempData["Success"] = $"{result.Message} Transaction ID: {result.Data?.TransactionId}";
        return RedirectToAction("Details", "Orders", new { id = orderId });
    }
}
