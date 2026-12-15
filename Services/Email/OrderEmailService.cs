using System.Text.Json;
using BusinessObjects.DTOs;
using BusinessObjects.Helpers;
using Repositories;

namespace Services.Email;

public sealed class OrderEmailService : IOrderEmailService
{
    private readonly IOrderEmailRepository _repository;
    private readonly IEmailService _email;
    public OrderEmailService(IOrderEmailRepository repository, IEmailService email)
    { _repository = repository; _email = email; }

    public List<int> GetQueuedIds(int limit) => _repository.GetQueuedIds(limit);

    public void Dispatch(int orderId)
    {
        var message = _repository.TryClaim(orderId);
        if (message == null) return;
        bool sent;
        string? reason;
        try
        {
            var order = JsonSerializer.Deserialize<OrderEmailSnapshot>(message.Payload);
            if (order == null || order.OrderId != orderId || order.Items == null || order.Items.Count == 0 || !OrderEmailRules.IsRecipientValid(message.Recipient))
            {
                sent = false; reason = "Invalid order email snapshot or recipient.";
            }
            else
            {
                sent = _email.Send(message.Recipient, OrderReceiptTemplate.Subject(orderId), OrderReceiptTemplate.Render(order));
                reason = sent ? null : "SMTP did not confirm submission. Verify before any manual resend.";
            }
        }
        catch (Exception)
        {
            sent = false; reason = "Email dispatch failed. Verify before any manual resend.";
        }
        // Do not retry SMTP if completing the status fails after submission.
        // Such a row remains Sending and requires manual verification.
        _repository.Complete(orderId, sent, reason);
    }
}
