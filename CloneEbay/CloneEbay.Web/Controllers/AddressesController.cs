using BusinessObjects.Constants;
using CloneEbay.Web.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CloneEbay.Web.Controllers;

/// <summary>SKELETON - owner: Member 3. Replace the Todo view with real actions / views.</summary>
[Authorize]
public class AddressesController : Controller
{
    public IActionResult Index()
    {
        return View("~/Views/Shared/Todo.cshtml", new TodoViewModel
        {
            Title = "My delivery addresses",
            Owner = "Member 3",
            Requirements = new List<string>
            {
            "List / add / edit / delete addresses (modal forms)",
            "Choose the default address"
            },
            Hints = new List<string>
            {
            "Service: Services/Skeleton/IAddressService.cs (already registered in DependencyInjection.cs)",
            "Repository + DAO: Repositories/AddressRepository.cs, DataAccessLayer/AddressDAO.cs"
            }
        });
    }
}
