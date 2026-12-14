using BusinessObjects.Models;
using CloneEbay.Web.Helpers;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Services;

namespace CloneEbay.Web.Controllers;

[Authorize]
[ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
public class AddressesController : Controller
{
    private readonly IAddressService _addresses;
    public AddressesController(IAddressService addresses) => _addresses = addresses;
    [AllowAnonymous]
    [HttpGet]
    public IActionResult ShippingOptions() => Json(ShippingAddressRules.Data);
    [HttpGet]
    public IActionResult Index() => View();
    [HttpGet]
    public IActionResult List() => User.GetUserId() > 0 ? Json(_addresses.GetByUser(User.GetUserId())) : Unauthorized();
    [HttpPost]
    public IActionResult Save([Bind("Id,FullName,Phone,Street,Street2,PostalCode,City,State,Country,IsDefault")] Address address)
    {
        if (!ModelState.IsValid) return BadRequest();
        return Json(_addresses.Save(User.GetUserId(), address));
    }
    [HttpPost]
    public IActionResult Delete(int addressId) => Json(_addresses.Delete(User.GetUserId(), addressId));
    [HttpPost]
    public IActionResult SetDefault(int addressId) => Json(_addresses.SetDefault(User.GetUserId(), addressId));
}
