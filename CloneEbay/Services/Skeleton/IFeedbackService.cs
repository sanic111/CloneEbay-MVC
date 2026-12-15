using BusinessObjects.DTOs;
using BusinessObjects.Models;

namespace Services;

/// <summary>Seller reputation score computed from positive feedback. Owner: Group 2 / 5.</summary>
public interface IFeedbackService
{
    Feedback? GetBySeller(int sellerId);
    ServiceResult Recalculate(int sellerId);
}
