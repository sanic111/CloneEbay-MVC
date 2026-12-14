using BusinessObjects.Constants;
using BusinessObjects.DTOs;
using CloneEbay.Web.Helpers;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Services;

namespace CloneEbay.Web.Controllers;
[Authorize(Roles = Roles.Buyer)]
[ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
public sealed class BuyingActivityController : Controller
{
    private readonly IBuyingActivityService _activity;
    private readonly IOfferService _offers;
    public BuyingActivityController(IBuyingActivityService activity, IOfferService offers)
    { _activity = activity; _offers = offers; }

    [HttpGet]
    public IActionResult Index(string? tab = "bids", int page = 1)
    {
        var model = _activity.GetPage(User.GetUserId(), tab, page);
        if (model == null) return Forbid();
        return View(model);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public IActionResult Withdraw(int productId, int offerId, int page = 1)
    {
        // Reuse Phase 4 ownership and expiry checks. Never accept buyerId from the browser.
        var result = ModelState.IsValid ? _offers.Withdraw(User.GetUserId(), productId, offerId)
            : new OfferSubmission(false, "Invalid offer request.");
        TempData[result.Success ? "Success" : "Error"] = result.Message;
        return RedirectToAction(nameof(Index), new { tab = "offers", page = Math.Max(1, page) });
    }
}
