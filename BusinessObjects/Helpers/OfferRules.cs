namespace BusinessObjects.Helpers;

public static class OfferRules
{
    public const int MaxAttempts = 3;
    public const string Pending = "Pending", Accepted = "Accepted", Declined = "Declined",
        Expired = "Expired", Withdrawn = "Withdrawn";
    public static bool ValidAmount(decimal amount, decimal listedPrice) =>
        AuctionRules.ValidAmount(amount) && amount < listedPrice;
    public static string Decide(decimal amount, decimal? autoAccept, decimal? autoDecline) =>
        autoAccept.HasValue && amount >= autoAccept.Value ? Accepted :
        autoDecline.HasValue && amount < autoDecline.Value ? Declined : Pending;
    public static DateTime Deadline(DateTime now, string status) =>
        status == Accepted ? now.AddDays(4) : now.AddHours(24);
    public static bool IsActive(string status, DateTime expiry, bool purchased, DateTime now) =>
        !purchased && expiry > now && (status == Pending || status == Accepted);
    public static bool CanWithdraw(string status, DateTime expiry, bool purchased, DateTime now) =>
        status == Pending && IsActive(status, expiry, purchased, now);
    public static bool ShouldExpire(string status, DateTime expiry, bool purchased, DateTime now) =>
        !purchased && expiry <= now && (status == Pending || status == Accepted);
}
