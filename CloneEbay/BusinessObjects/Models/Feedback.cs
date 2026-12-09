namespace BusinessObjects.Models;

/// <summary>Table [Feedback]. Owner: Group 2. Add navigation properties here when you need them
/// (and configure the relationship in CloneEbayContext.OnModelCreating).</summary>
public class Feedback
{
    public int Id { get; set; }
    public int? SellerId { get; set; }
    public decimal? AverageRating { get; set; }
    public int? TotalReviews { get; set; }
    public decimal? PositiveRate { get; set; }
}
