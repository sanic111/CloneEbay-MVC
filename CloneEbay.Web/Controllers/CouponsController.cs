using BusinessObjects.DTOs;
using BusinessObjects.Helpers;
using CloneEbay.Web.Helpers;
using CloneEbay.Web.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Services;

namespace CloneEbay.Web.Controllers;

/// <summary>Member 5: view active coupons, validate codes, and preview checkout discounts.</summary>
[Authorize]
public class CouponsController : Controller
{
    private readonly ICouponService _coupons;
    private readonly ICartService _cart;
    private readonly IOrderService _orders;

    public CouponsController(ICouponService coupons, ICartService cart, IOrderService orders)
    {
        _coupons = coupons;
        _cart = cart;
        _orders = orders;
    }

    [HttpGet]
    public IActionResult Index()
    {
        var vm = new CouponIndexViewModel
        {
            ActiveCoupons = _coupons.GetActiveCoupons()
        };
        return View(vm);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Check(string? code)
    {
        var result = _coupons.Validate(code ?? "", null);
        var vm = new CouponIndexViewModel
        {
            ActiveCoupons = _coupons.GetActiveCoupons(),
            CodeInput = code?.Trim(),
            ValidationSuccess = result.Success,
            ValidationMessage = result.Message,
            ValidatedCoupon = result.Data
        };
        return View(nameof(Index), vm);
    }

    /// <summary>Server-side coupon preview for Checkout (re-quotes prices from DB; never trusts browser prices).</summary>
    [HttpPost]
    [AllowAnonymous]
    [ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
    public IActionResult ValidateCheckout([FromBody] CouponCheckoutRequest? request)
    {
        if (request == null || string.IsNullOrWhiteSpace(request.Code))
            return Json(new { success = false, message = "Please enter a coupon code." });

        var userId = User.GetUserId();
        var purchaseType = string.IsNullOrWhiteSpace(request.PurchaseType)
            ? PurchaseRules.FixedPrice
            : request.PurchaseType;

        List<CartLine> lines;
        if (PurchaseRules.IsSpecial(purchaseType))
        {
            if (userId <= 0 || !request.ProductId.HasValue || request.ProductId.Value <= 0)
                return Json(new { success = false, message = "Sign in to apply a coupon to this purchase." });

            var specialLine = _orders.QuoteSpecial(userId, request.ProductId.Value, purchaseType, request.OfferId);
            if (specialLine == null)
                return Json(new { success = false, message = "This purchase is no longer available." });

            lines = new List<CartLine> { specialLine };
        }
        else if (request.Direct)
        {
            if (!request.ProductId.HasValue || request.ProductId.Value <= 0 || request.Quantity <= 0)
                return Json(new { success = false, message = "Invalid checkout item." });

            lines = _cart.Quote(new List<CartInput>
            {
                new() { ProductId = request.ProductId.Value, Quantity = request.Quantity }
            });
        }
        else if (userId > 0)
        {
            var cartInputs = _cart.GetServerCart(userId)
                .Select(c => new CartInput { ProductId = c.ProductId, Quantity = c.Quantity })
                .ToList();
            lines = cartInputs.Count > 0 ? _cart.Quote(cartInputs) : new List<CartLine>();
        }
        else
        {
            var inputs = request.Items?
                .Where(i => i != null && i.ProductId > 0 && i.Quantity > 0)
                .Select(i => new CartInput { ProductId = i.ProductId, Quantity = i.Quantity })
                .ToList() ?? new List<CartInput>();
            lines = inputs.Count > 0 ? _cart.Quote(inputs) : new List<CartLine>();
        }

        var preview = _coupons.PreviewForLines(request.Code, lines);
        if (!preview.Success || preview.Data == null)
            return Json(new { success = false, message = preview.Message });

        return Json(new
        {
            success = true,
            message = preview.Message,
            code = preview.Data.Code,
            discountPercent = preview.Data.DiscountPercent,
            subtotal = preview.Data.Subtotal,
            discountAmount = preview.Data.DiscountAmount,
            finalTotal = preview.Data.FinalTotal
        });
    }
}
