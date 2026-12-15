using BusinessObjects.Helpers;
using BusinessObjects.DTOs;
using BusinessObjects.Models;
using CloneEbay.Web.Helpers;
using CloneEbay.Web.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Services;

namespace CloneEbay.Web.Controllers;

[AllowAnonymous]
[ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
public class CheckoutController : Controller
{
    private readonly ICartService _cart;
    private readonly IAddressService _addresses;
    private readonly IOrderService _orders;
    private readonly IPaymentService _payments;

    public CheckoutController(ICartService cart, IAddressService addresses, IOrderService orders, IPaymentService payments)
    {
        _cart = cart;
        _addresses = addresses;
        _orders = orders;
        _payments = payments;
    }

    [HttpPost]
    public IActionResult BuyNow(int productId, int quantity = 1, string? checkoutMode = null)
    {
        if (!ModelState.IsValid || productId <= 0 || quantity <= 0 || (checkoutMode != null && checkoutMode != "guest" && checkoutMode != "signin")) return BadRequest();
        var line = _cart.Quote(new() { new CartInput { ProductId = productId, Quantity = quantity } })[0];
        if (!line.Available)
        {
            TempData["Error"] = line.Message;
            return RedirectToAction("Details", "Products", new { id = productId });
        }
        if (User.GetUserId() <= 0 && checkoutMode == "signin")
            return RedirectToAction("Login", "Auth", new { returnUrl = Url.Action(nameof(Index), "Checkout", new { productId, quantity }) });
        if (User.GetUserId() <= 0 && checkoutMode == "guest" && line.UnitPrice >= 5000m)
        {
            TempData["Error"] = "Please sign in to purchase items priced at $5,000 or more.";
            return RedirectToAction("Details", "Products", new { id = productId });
        }
        return RedirectToAction(nameof(Index), new { productId, quantity, guest = User.GetUserId() <= 0 && checkoutMode == "guest" });
    }

    [HttpGet]
    public IActionResult Index(int? productId, int quantity = 1, bool guest = false, string purchaseType = PurchaseRules.FixedPrice, int? offerId = null)
    {
        if (!ModelState.IsValid || quantity <= 0 || (productId.HasValue && productId.Value <= 0)) return BadRequest();
        var userId = User.GetUserId();
        var vm = new CheckoutStartViewModel { ProductId = productId, Quantity = quantity, ShowChoice = userId <= 0 && !guest, IsGuest = userId <= 0 && guest, EnableTestOrder = false };
        if (productId.HasValue)
        {
            var line = _cart.Quote(new() { new CartInput { ProductId = productId.Value, Quantity = quantity } })[0];
            if (!line.Available) { TempData["Error"] = line.Message; return RedirectToAction("Index", "Cart"); }
            if (userId <= 0 && guest && line.UnitPrice >= 5000m)
            {
                TempData["Error"] = "Please sign in to purchase items priced at $5,000 or more.";
                return RedirectToAction(nameof(Index), new { productId, quantity, guest = false });
            }
        }
        return View(vm);
    }

    /// <summary>Production Confirm &amp; Pay flow (Member 3 + Member 4):
    /// creates/reuses the Pending order by RequestId, then charges via IPaymentService without duplicating stock deductions.</summary>
    [HttpPost]
    public IActionResult ConfirmAndPay([FromBody] ConfirmCheckoutRequest? request)
    {
        if (!ModelState.IsValid || request == null || request.Order == null) return BadRequest();
        if (string.IsNullOrWhiteSpace(request.PaymentMethod))
            return Json(new { success = false, message = "Please select a payment method." });

        var userId = User.GetUserId();
        int? buyerId = userId > 0 ? userId : null;

        var orderResult = _orders.PlaceOrder(buyerId, request.Order);
        if (!orderResult.Success || orderResult.Data == null)
        {
            return Json(new { success = false, message = orderResult.Message });
        }

        var order = orderResult.Data;
        var payResult = buyerId.HasValue
            ? _payments.Pay(order.Id, buyerId.Value, request.PaymentMethod)
            : _payments.PayForGuest(order.Id, request.Order.RequestId, request.PaymentMethod);

        if (!payResult.Success || payResult.Data == null)
        {
            return Json(new
            {
                success = false,
                message = payResult.Message,
                orderId = order.Id,
                orderStatus = order.Status,
                detailUrl = buyerId.HasValue ? Url.Action("Details", "Orders", new { id = order.Id }) : null
            });
        }

        var payment = payResult.Data;
        var finalOrderStatus = string.Equals(payment.Method, "COD", StringComparison.OrdinalIgnoreCase) ? "Confirmed" : "Paid";
        return Json(new
        {
            success = true,
            message = payResult.Message,
            orderId = order.Id,
            total = payment.Amount ?? order.TotalPrice,
            orderStatus = finalOrderStatus,
            paymentStatus = payment.Status,
            paymentMethod = payment.Method,
            transactionId = payment.TransactionId,
            detailUrl = buyerId.HasValue ? Url.Action("Details", "Orders", new { id = order.Id }) : null
        });
    }

    [HttpPost]
    public IActionResult ValidateGuestAddress(string? email, string? firstName, string? lastName,
        string? street, string? street2, string? city, string? state, string? country,
        string? postalCode, string? countryCode, string? phoneNumber)
    {
        if (User.GetUserId() > 0 || !ModelState.IsValid) return BadRequest();
        if (string.IsNullOrWhiteSpace(firstName) || string.IsNullOrWhiteSpace(lastName))
            return Json(ServiceResult.Fail("Enter your first and last name."));
        if (string.IsNullOrWhiteSpace(postalCode) || postalCode.Trim().Length > 20)
            return Json(ServiceResult.Fail("Enter a valid ZIP code."));
        if (string.IsNullOrWhiteSpace(street) || (street2?.Length ?? 0) > 100)
            return Json(ServiceResult.Fail("Enter a valid street address."));
        if (!ShippingAddressRules.Data.Countries.Any(c => c.DialCode == countryCode) || string.IsNullOrWhiteSpace(phoneNumber))
            return Json(ServiceResult.Fail("Enter a valid phone number and country code."));
        var address = new Address
        {
            FullName = $"{firstName.Trim()} {lastName.Trim()}",
            Street = street,
            City = city,
            State = state,
            Country = country,
            Street2 = street2,
            PostalCode = postalCode,
            Phone = countryCode + " " + phoneNumber.Trim()
        };
        // Guest details are validated only; no Address row is created for an anonymous buyer.
        return Json(_addresses.ValidateGuest(email, address));
    }
}
