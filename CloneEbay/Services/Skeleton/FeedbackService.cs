using BusinessObjects.DTOs;
using BusinessObjects.Models;
using Repositories;

namespace Services;

/// <summary>Seller reputation score computed from positive feedback. Owner: Group 2 / 5.
/// Rules: controllers call this service only; this service calls repositories only (never DbContext).</summary>
public class FeedbackService : IFeedbackService
{
    private readonly IFeedbackRepository _feedbackRepository;

    public FeedbackService(IFeedbackRepository feedbackRepository)
    {
        _feedbackRepository = feedbackRepository;
    }

    public Feedback? GetBySeller(int sellerId)
        => throw new NotImplementedException("TODO (Group 2 / 5): implement GetBySeller");

    public ServiceResult Recalculate(int sellerId)
        => throw new NotImplementedException("TODO (Group 2 / 5): implement Recalculate");
}
