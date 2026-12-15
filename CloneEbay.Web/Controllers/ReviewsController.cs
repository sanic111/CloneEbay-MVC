using CloneEbay.Web.Helpers;
using CloneEbay.Web.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Services;

namespace CloneEbay.Web.Controllers;

/// <summary>Member 5: buyer product reviews (stars + comment) for delivered order items.</summary>
[Authorize]
public class ReviewsController : Controller
{
    private readonly IReviewService _reviews;

    public ReviewsController(IReviewService reviews)
    {
        _reviews = reviews;
    }

    [HttpGet]
    public IActionResult Index()
    {
        var userId = User.GetUserId();
        if (userId <= 0) return Challenge();

        var vm = new ReviewIndexViewModel
        {
            Reviews = _reviews.GetDetailsByReviewer(userId),
            ReviewableItems = _reviews.GetReviewableItems(userId)
        };
        return View(vm);
    }

    [HttpGet]
    public IActionResult Create(int? productId = null, string? returnUrl = null)
    {
        var userId = User.GetUserId();
        if (userId <= 0) return Challenge();

        var reviewable = _reviews.GetReviewableItems(userId);
        var selected = productId.HasValue
            ? reviewable.FirstOrDefault(x => x.ProductId == productId.Value)
            : reviewable.FirstOrDefault();

        var vm = new CreateReviewViewModel
        {
            ProductId = selected?.ProductId ?? productId ?? 0,
            ProductTitle = selected?.ProductTitle,
            Rating = 5,
            ReturnUrl = returnUrl,
            ReviewableItems = reviewable
        };
        return View(vm);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Create(CreateReviewViewModel model)
    {
        var userId = User.GetUserId();
        if (userId <= 0) return Challenge();

        if (!ModelState.IsValid)
        {
            model.ReviewableItems = _reviews.GetReviewableItems(userId);
            model.ProductTitle = model.ReviewableItems.FirstOrDefault(x => x.ProductId == model.ProductId)?.ProductTitle;
            return View(model);
        }

        var result = _reviews.Create(userId, model.ProductId, model.Rating, model.Comment);
        if (!result.Success)
        {
            ModelState.AddModelError(string.Empty, result.Message);
            model.ReviewableItems = _reviews.GetReviewableItems(userId);
            model.ProductTitle = model.ReviewableItems.FirstOrDefault(x => x.ProductId == model.ProductId)?.ProductTitle;
            return View(model);
        }

        TempData["Success"] = result.Message;
        if (!string.IsNullOrWhiteSpace(model.ReturnUrl) && Url.IsLocalUrl(model.ReturnUrl))
            return Redirect(model.ReturnUrl);

        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Delete(int id)
    {
        var userId = User.GetUserId();
        if (userId <= 0) return Challenge();

        var result = _reviews.Delete(userId, id);
        TempData[result.Success ? "Success" : "Error"] = result.Message;
        return RedirectToAction(nameof(Index));
    }
}
