using BusinessObjects.Constants;
using CloneEbay.Web.Helpers;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Services;

namespace CloneEbay.Web.Controllers;
[ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
public sealed class AuctionsController : Controller
{
    private readonly IBidService _bids;
    public AuctionsController(IBidService bids) => _bids = bids;

    [AllowAnonymous, HttpGet]
    public IActionResult Status(int productId)
    {
        var snapshot = _bids.GetSnapshot(productId, User.GetUserId());
        return snapshot == null ? NotFound() : Json(snapshot);
    }

    [Authorize(Roles = Roles.Buyer), HttpPost]
    public IActionResult PlaceBid(int productId, decimal maximumBid, Guid requestId, bool commitment)
    {
        if (!ModelState.IsValid || !commitment)
        {
            TempData["Error"] = "Enter a valid maximum bid and confirm your commitment to buy.";
        }
        else
        {
            var result = _bids.PlaceBid(User.GetUserId(), productId, maximumBid, requestId);
            TempData[result.Success ? "Success" : "Error"] = result.Message;
        }
        return RedirectToAction("Details", "Products", new { id = productId });
    }
}
