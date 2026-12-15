using BusinessObjects.DTOs;
using BusinessObjects.Models;

namespace Services;

/// <summary>Chat history store (buyer <-> seller). Owner: Group 5 (Interaction).</summary>
public interface IMessageService
{
    ServiceResult<Message> Send(int senderId, int receiverId, string content);
    List<Message> GetConversation(int userId, int otherUserId);
}
