using BusinessObjects.Constants;
using CloneEbay.Web.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CloneEbay.Web.Controllers;

/// <summary>SKELETON - owner: Group 5 (Interaction). Replace the Todo view with real actions / views.</summary>
[Authorize(Roles = Roles.BuyerOrSeller)]
public class ChatController : Controller
{
    public IActionResult Index()
    {
        return View("~/Views/Shared/Todo.cshtml", new TodoViewModel
        {
            Title = "Chat with seller",
            Owner = "Group 5 (Interaction)",
            Requirements = new List<string>
            {
            "Realtime chat buyer <-> seller (SignalR/WebSocket)",
            "Chat history stored in the Message table"
            },
            Hints = new List<string>
            {
            "Service: Services/Skeleton/IMessageService.cs (already registered in DependencyInjection.cs)",
            "Hub skeleton: Hubs/ChatHub.cs (mapped at /hubs/chat)"
            }
        });
    }
}
