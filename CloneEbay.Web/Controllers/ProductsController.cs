using BusinessObjects.DTOs;
using CloneEbay.Web.Helpers;
using CloneEbay.Web.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Services;

namespace CloneEbay.Web.Controllers;

/// <summary>Member 2: public product list (paging, filter by category / price / name, sort) and product detail.
/// Anonymous on purpose. No response caching: the layout shows the user name.</summary>
[AllowAnonymous]
public class ProductsController : Controller
{
    private readonly IProductService _products;
    private readonly ICategoryService _categories;
    private readonly IReviewService _reviews;

    public ProductsController(IProductService products, ICategoryService categories, IReviewService reviews)
    {
        _products = products;
        _categories = categories;
        _reviews = reviews;
    }

    [HttpGet]
    public IActionResult Index([FromQuery] ProductListQuery query)
    {
        var result = _products.Search(query);

        return View(new ProductListViewModel
        {
            // echo the normalized values the page was really built with
            Query = new ProductListQuery
            {
                Keyword = query.Keyword?.Trim(),
                CategoryId = query.CategoryId > 0 ? query.CategoryId : null,
                MinPrice = query.MinPrice,
                MaxPrice = query.MaxPrice,
                SortBy = query.SortBy,
                Page = result.Page,
                PageSize = result.PageSize
            },
            Result = result,
            Categories = _categories.GetAll()
        });
    }

    [HttpGet]
    public IActionResult Details(int id)
    {
        var product = _products.GetDetail(id);
        if (product == null) return NotFound();

        var userId = User.GetUserId();
        return View(new ProductDetailViewModel
        {
            Product = product,
            Related = _products.GetRelated(product, 4),
            CanReview = userId > 0 && _reviews.CanReview(userId, product.Id)
        });
    }
}
