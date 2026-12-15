using BusinessObjects.DTOs;
using BusinessObjects.Helpers;
using BusinessObjects.Models;
using Repositories;
using Services.Email;
using Xunit;

namespace CloneEbay.Tests;

public class OrderEmailTests
{
    private static OrderEmailOutbox Message(string? email = "buyer@example.com", string type = "BestOffer") =>
        OrderEmailRules.Create(new Order { Id = 42, TotalPrice = 1300m },
            new Address { FullName = "A <script>", Street = "123 & Street", City = "Ward", Country = "Vietnam" },
            email, new() { new OrderEmailLine { Title = "Laptop <b>", Quantity = 1, UnitPrice = 1300m, PurchaseType = type } });

    private sealed class RecordingRepo : IOrderEmailRepository
    {
        public OrderEmailOutbox Row = Message();
        public bool FailComplete { get; set; }
        public List<int> GetQueuedIds(int limit) => Row.Status == "Queued" ? new() { Row.OrderId } : new();
        public OrderEmailOutbox? TryClaim(int id)
        {
            if (id != Row.OrderId || Row.Status != "Queued") return null;
            Row.Status = "Sending"; return Row;
        }
        public void Complete(int id, bool sent, string? reason)
        {
            if (FailComplete) throw new InvalidOperationException("Database unavailable");
            Row.Status = sent ? "Sent" : "Failed"; Row.FailureReason = reason;
        }
    }
    private sealed class RecordingMail : IEmailService
    {
        public int Calls;
        public bool Succeeds = true;
        public bool Throws;
        public string? Recipient, Subject, Body;
        public bool Send(string to, string subject, string htmlBody)
        {
            Calls++; Recipient = to; Subject = subject; Body = htmlBody;
            if (Throws) throw new InvalidOperationException("SMTP unavailable");
            return Succeeds;
        }
    }
    [Theory]
    [InlineData("FixedPrice", "Fixed price")]
    [InlineData("AuctionBuyItNow", "Auction - Buy It Now")]
    [InlineData("AuctionWon", "Winning bid")]
    [InlineData("BestOffer", "Accepted offer")]
    public void ReceiptUsesSnapshotPriceAndEscapesHtml(string type, string label)
    {
        var repo = new RecordingRepo { Row = Message("guest@example.com", type) };
        var smtp = new RecordingMail(); var service = new OrderEmailService(repo, smtp);
        service.Dispatch(42); service.Dispatch(42);
        Assert.Equal(1, smtp.Calls); Assert.Equal("Sent", repo.Row.Status);
        Assert.Equal("guest@example.com", smtp.Recipient);
        Assert.Contains("#42", smtp.Subject!); Assert.Contains("US $1,300.00", smtp.Body!);
        Assert.Contains(label, smtp.Body!); Assert.Contains("&lt;script&gt;", smtp.Body!);
        Assert.DoesNotContain("<script>", smtp.Body!); Assert.Contains("123 &amp; Street", smtp.Body!);
        Assert.Contains("not a payment receipt", smtp.Body!);
    }
    [Theory]
    [InlineData(null)]
    [InlineData("not-an-email")]
    [InlineData("Name <buyer@example.com>")]
    [InlineData("buyer@example.com\r\nBcc: x@example.com")]
    public void InvalidRecipientSkipsWithoutSending(string? address)
    {
        var repo = new RecordingRepo { Row = Message(address) }; var smtp = new RecordingMail();
        new OrderEmailService(repo, smtp).Dispatch(42);
        Assert.Equal("Skipped", repo.Row.Status); Assert.Equal(0, smtp.Calls);
    }
    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void FailedOrAmbiguousSmtpDoesNotResend(bool throws)
    {
        var repo = new RecordingRepo(); var smtp = new RecordingMail { Succeeds = false, Throws = throws };
        var service = new OrderEmailService(repo, smtp); service.Dispatch(42); service.Dispatch(42);
        Assert.Equal(1, smtp.Calls); Assert.Equal("Failed", repo.Row.Status);
    }
    [Fact]
    public void StatusWriteFailureAfterSendDoesNotResend()
    {
        var repo = new RecordingRepo { FailComplete = true }; var smtp = new RecordingMail();
        var service = new OrderEmailService(repo, smtp);
        Assert.Throws<InvalidOperationException>(() => service.Dispatch(42));
        service.Dispatch(42); Assert.Equal(1, smtp.Calls); Assert.Equal("Sending", repo.Row.Status);
    }
}
