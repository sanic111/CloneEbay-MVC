using BusinessObjects.Models;
using BusinessObjects.DTOs;

namespace BusinessObjects.Helpers;

// Shared pure rules: both read projections and transactional writes use the same calculation.
public static class AuctionRules
{
    public const decimal MaxMoney = 99999999.99m;
    public sealed record Standing(int? LeaderId, decimal CurrentPrice, decimal? LeaderMaximum, bool ReserveMet);

    public static decimal Increment(decimal price) => price switch
    {
        < 1m => .05m,
        < 5m => .25m,
        < 25m => .50m,
        < 100m => 1m,
        < 250m => 2.50m,
        < 500m => 5m,
        < 1000m => 10m,
        < 2500m => 25m,
        < 5000m => 50m,
        _ => 100m
    };

    public static bool ValidAmount(decimal amount) => amount > 0 && amount <= MaxMoney && decimal.Round(amount, 2) == amount;

    public static List<Bid> ValidBids(decimal opening, IEnumerable<Bid> bids) => bids
        .Where(b => b.BidderId > 0 && b.Amount.HasValue && ValidAmount(b.Amount.Value) && b.Amount.Value >= opening)
        .OrderBy(b => b.BidTime ?? DateTime.MinValue).ThenBy(b => b.Id).ToList();

    public static Standing Calculate(decimal opening, decimal? reserve, IEnumerable<Bid> bids)
    {
        // One maximum per buyer. For equal maxima, earliest submission of that maximum wins.
        var ranked = ValidBids(opening, bids).GroupBy(b => b.BidderId!.Value)
            .Select(g => g.OrderByDescending(b => b.Amount).ThenBy(b => b.BidTime ?? DateTime.MinValue).ThenBy(b => b.Id).First())
            .OrderByDescending(b => b.Amount).ThenBy(b => b.BidTime ?? DateTime.MinValue).ThenBy(b => b.Id).ToList();
        if (ranked.Count == 0) return new(null, opening, null, !reserve.HasValue);
        decimal top = ranked[0].Amount!.Value;
        decimal price = opening;
        if (ranked.Count > 1)
        {
            decimal second = ranked[1].Amount!.Value;
            price = Math.Min(top, Math.Max(opening, second + Increment(second)));
        }
        bool met = !reserve.HasValue || top >= reserve.Value;
        // Demo reserve policy: raise to reserve only when the leader can meet it.
        if (reserve.HasValue && met) price = Math.Max(price, reserve.Value);
        return new(ranked[0].BidderId, price, top, met);
    }

    public static decimal Minimum(decimal opening, Standing standing, decimal? ownMax, bool leading)
    {
        if (leading && ownMax.HasValue) return ownMax.Value + .01m;
        return Math.Max(standing.LeaderId.HasValue ? standing.CurrentPrice + Increment(standing.CurrentPrice) : opening,
            ownMax.HasValue ? ownMax.Value + .01m : 0m);
    }

    // Price history represents displayed price after accepted maximum submissions, not private amounts.
    public static List<PublicBidEvent> History(decimal opening, decimal? reserve, IEnumerable<Bid> bids)
    {
        var valid = ValidBids(opening, bids);
        var aliases = new Dictionary<int, int>();
        var prefix = new List<Bid>();
        var events = new List<PublicBidEvent>();
        foreach (var b in valid)
        {
            int id = b.BidderId!.Value;
            if (!aliases.ContainsKey(id)) aliases[id] = aliases.Count + 1;
            var old = Calculate(opening, reserve, prefix);
            prefix.Add(b);
            var now = Calculate(opening, reserve, prefix);
            // Do not advertise a private maximum increase when public price and leader didn't change.
            if (old.CurrentPrice != now.CurrentPrice || old.LeaderId != now.LeaderId)
                events.Add(new($"Bidder {aliases[now.LeaderId!.Value]}", now.CurrentPrice,
                    b.BidTime.HasValue ? DateTime.SpecifyKind(b.BidTime.Value, DateTimeKind.Utc) : null));
        }
        return events.TakeLast(20).Reverse().ToList();
    }
}
