namespace BusinessObjects.Models;

/// <summary>One immutable order-received message per order; status is changed by the mail worker.</summary>
public sealed class OrderEmailOutbox
{
    public int OrderId { get; set; }
    public string Recipient { get; set; } = "";
    public string Payload { get; set; } = "";
    public string Status { get; set; } = "Queued";
    public DateTime CreatedAt { get; set; }
    public DateTime? ClaimedAt { get; set; }
    public DateTime? CompletedAt { get; set; }
    public string? FailureReason { get; set; }
}
