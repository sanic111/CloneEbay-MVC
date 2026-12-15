using System.Diagnostics;
using CloneEbay.Web.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Services;

namespace CloneEbay.Web.Controllers;

[AllowAnonymous]
public class HomeController : Controller
{
    private readonly IProductService _products;
    private readonly ICategoryService _categories;
    private readonly ILogger<HomeController> _logger;

    public HomeController(IProductService products, ICategoryService categories, ILogger<HomeController> logger)
    {
        _products = products;
        _categories = categories;
        _logger = logger;
    }

    public IActionResult Index()
    {
        return View(new HomeViewModel
        {
            Categories = _categories.GetAll(),
            Latest = _products.GetLatest(12)
        });
    }

    /// <summary>Unhandled exception (HTTP 5xx): logged with the correlation id, the page only shows the id.</summary>
    [IgnoreAntiforgeryToken]
    public IActionResult Error()
    {
        var feature = HttpContext.Features.Get<IExceptionHandlerFeature>();
        if (feature != null)
        {
            _logger.LogError(feature.Error, "Unhandled server error {Method} {Path}",
                HttpContext.Request.Method, feature.Path);
        }

        Response.StatusCode = StatusCodes.Status500InternalServerError;
        return View("Error", new ErrorViewModel
        {
            RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier,
            StatusCode = 500,
            Message = "An unexpected error occurred. Please try again later."
        });
    }

    /// <summary>404, 403, 429 ... reached through UseStatusCodePagesWithReExecute. 4xx = client error, 5xx = server error.</summary>
    [IgnoreAntiforgeryToken]
    public IActionResult Status(int code = 404)
    {
        var message = code switch
        {
            404 => "The page you are looking for does not exist.",
            403 => "You do not have permission to open this page.",
            429 => "Too many requests. Please wait a moment and try again.",
            _ => "The request could not be completed."
        };

        if (code >= 500) _logger.LogError("Status code {Code} for {Path}", code, HttpContext.Request.Path);
        else _logger.LogWarning("Client error {Code} for {Path}", code, HttpContext.Request.Path);

        return View("Error", new ErrorViewModel
        {
            RequestId = HttpContext.TraceIdentifier,
            StatusCode = code,
            Message = message
        });
    }
}
