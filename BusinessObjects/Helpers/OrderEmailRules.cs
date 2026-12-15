using System.Net.Mail;
using BusinessObjects.Models;
using BusinessObjects.DTOs;
using System.Text.Json;

namespace BusinessObjects.Helpers;

public static class OrderEmailRules
{
    public static bool IsRecipientValid(string? email)
    {
        var value = email?.Trim();
        return !string.IsNullOrEmpty(value) && value.Length <= 254 &&
            !value.Contains('\r') && !value.Contains('\n') &&
            MailAddress.TryCreate(value, out var address) &&
            string.Equals(address.Address, value, StringComparison.OrdinalIgnoreCase);
    }

    public static OrderEmailOutbox Create(Order order, Address address, string? email, List<OrderEmailLine> items)
    {
        var valid = IsRecipientValid(email);
        var now = DateTime.UtcNow;
        var snapshot = new OrderEmailSnapshot
        {
            OrderId = order.Id,
            OrderDateUtc = order.OrderDate ?? now,
            Name = address.FullName ?? "Buyer",
            Street = address.Street ?? "",
            Street2 = address.Street2,
            City = address.City,
            State = address.State,
            PostalCode = address.PostalCode,
            Country = address.Country,
            Total = Math.Max(0m, (order.TotalPrice ?? 0m) - (order.DiscountAmount ?? 0m)),
            Items = items
        };
        return new OrderEmailOutbox
        {
            OrderId = order.Id,
            Recipient = valid ? email!.Trim() : "",
            Payload = valid ? JsonSerializer.Serialize(snapshot) : "{}",
            Status = valid ? "Queued" : "Skipped",
            CreatedAt = now,
            CompletedAt = valid ? null : now,
            FailureReason = valid ? null : "No valid recipient."
        };
    }
}
