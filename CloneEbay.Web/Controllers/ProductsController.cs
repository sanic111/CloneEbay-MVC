using BusinessObjects.DTOs;
using BusinessObjects.Helpers;
using CloneEbay.Web.Helpers;
using CloneEbay.Web.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Services;

namespace CloneEbay.Web.Controllers;

/// <summary>Member 2: public product list (keywords + Advanced search filters, sort, paging), product detail,
/// Advanced search page, item-number lookup and Find stores.
/// Anonymous on purpose. No response caching: the layout shows the user name.</summary>
[AllowAnonymous]
public class ProductsController : Controller
{
    private readonly IProductService _products;
    private readonly ICategoryService _categories;

    public ProductsController(IProductService products, ICategoryService categories)
    {
        _products = products;
        _categories = categories;
    }

    [HttpGet]
    public IActionResult Index([FromQuery] ProductListQuery query)
    {
        // "Enter keywords or item number": a typed item number opens the product page
        if (ItemNumber.TryParse(query.Keyword, allowPlainId: false, out var itemId) && _products.GetDetail(itemId) != null)
            return RedirectToAction(nameof(Details), new { id = itemId });

        var q = _products.Normalize(query);
        var result = _products.Search(q);
        q.Page = result.Page;
        return View(new ProductListViewModel
        {
            // echo the normalized values the page was really built with
            Query = q,
            Result = result,
            Categories = _categories.GetAll()
        });
    }

    [HttpGet]
    public IActionResult Details(int id)
    {
        var product = _products.GetDetail(id);
        if (product == null) return NotFound();
        return View(new ProductDetailViewModel
        {
            Product = product,
            Related = _products.GetRelated(product, 10),
            Explore = _products.GetExplore(product, 10)
        });
    }

    /// <summary>Advanced search form. Query-string values prefill it ("Modify search").</summary>
    [HttpGet]
    public IActionResult Advanced([FromQuery] ProductListQuery query, string? mode = null)
    {
        var q = _products.Normalize(query);
        // the form works in VND: keep what the person typed instead of the converted USD value
        q.MinPriceVnd = query.MinPriceVnd; q.MaxPriceVnd = query.MaxPriceVnd;
        return View(new AdvancedSearchViewModel
        {
            Query = q,
            Mode = mode is "seller" or "item" or "stores" or "findstores" ? mode : "find",
            Categories = _categories.GetAll(),
            Countries = CountryList.All
        });
    }

    /// <summary>Advanced search - "By item number".</summary>
    [HttpGet]
    public IActionResult Item(string? number)
    {
        if (ItemNumber.TryParse(number, allowPlainId: true, out var id) && _products.GetDetail(id) != null)
            return RedirectToAction(nameof(Details), new { id });
        TempData["Error"] = "We couldn't find an item with that number. Check the number and try again.";
        return RedirectToAction(nameof(Advanced), new { mode = "item" });
    }

    /// <summary>Advanced search - "Find stores".</summary>
    [HttpGet]
    public IActionResult Stores(string? q)
    {
        return View(new StoreSearchViewModel { Text = q?.Trim(), Stores = _products.SearchStores(q) });
    }
}
