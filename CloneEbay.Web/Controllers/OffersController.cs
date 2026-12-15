using BusinessObjects.Constants;
using BusinessObjects.DTOs;
using CloneEbay.Web.Helpers;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Services;

namespace CloneEbay.Web.Controllers;
[Authorize(Roles = Roles.Buyer)]
[ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
public sealed class OffersController : Controller
{
    private readonly IOfferService _offers;
    public OffersController(IOfferService offers) => _offers = offers;
    [HttpGet]
    public IActionResult Status(int productId)
    {
        var snapshot = _offers.GetSnapshot(User.GetUserId(), productId);
        return snapshot == null ? NotFound() : Json(snapshot);
    }
    [HttpPost, ValidateAntiForgeryToken]
    public IActionResult MakeOffer(int productId, decimal amount, Guid requestId, bool commitment)
    {
        OfferSubmission result = ModelState.IsValid && commitment
            ? _offers.Submit(User.GetUserId(), productId, amount, requestId)
            : new(false, "Enter a valid offer and confirm your commitment to buy.");
        TempData[result.Success ? (result.Status == "Declined" || result.Status == "Pending" ? "Info" : "Success") : "Error"] = result.Message;
        return RedirectToAction("Details", "Products", new { id = productId, reviewOffer = true });
    }
    [HttpPost, ValidateAntiForgeryToken]
    public IActionResult Withdraw(int productId, int offerId)
    {
        var result = ModelState.IsValid ? _offers.Withdraw(User.GetUserId(), productId, offerId) : new OfferSubmission(false, "Invalid offer request.");
        TempData[result.Success ? "Success" : "Error"] = result.Message;
        return RedirectToAction("Details", "Products", new { id = productId, reviewOffer = true });
    }
}
