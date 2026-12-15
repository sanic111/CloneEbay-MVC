using BusinessObjects.DTOs;
using BusinessObjects.Models;
using Repositories;

namespace Services;

/// <summary>Chat history store (buyer <-> seller). Owner: Group 5 (Interaction).
/// Rules: controllers call this service only; this service calls repositories only (never DbContext).</summary>
public class MessageService : IMessageService
{
    private readonly IMessageRepository _messageRepository;

    public MessageService(IMessageRepository messageRepository)
    {
        _messageRepository = messageRepository;
    }

    public ServiceResult<Message> Send(int senderId, int receiverId, string content)
        => throw new NotImplementedException("TODO (Group 5 (Interaction)): implement Send");

    public List<Message> GetConversation(int userId, int otherUserId)
        => throw new NotImplementedException("TODO (Group 5 (Interaction)): implement GetConversation");
}
