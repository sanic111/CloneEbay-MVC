using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;

namespace CloneEbay.Web.Hubs;

/// <summary>
/// SKELETON (Group 5 - Interaction layer): realtime chat over WebSocket (SignalR). Mapped at /hubs/chat.
/// The JWT cookie authenticates the connection. TODO: store each message through IMessageService,
/// send it to the receiver's connection(s) (Clients.User(...)), keep the history for reloads.
/// </summary>
[Authorize]
public class ChatHub : Hub
{
    public Task SendMessage(int receiverId, string content)
        => throw new HubException("Chat is not implemented yet (Group 5).");
}
