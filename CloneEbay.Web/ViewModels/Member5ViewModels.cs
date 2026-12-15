using System.ComponentModel.DataAnnotations;
using BusinessObjects.DTOs;
using BusinessObjects.Models;

namespace CloneEbay.Web.ViewModels;

public class ReviewIndexViewModel
{
    public List<BuyerReviewDto> Reviews { get; set; } = new();
    public List<ReviewableItemDto> ReviewableItems { get; set; } = new();
}

public class CreateReviewViewModel
{
    [Required(ErrorMessage = "Please select a product to review.")]
    [Range(1, int.MaxValue, ErrorMessage = "Please select a product to review.")]
    public int ProductId { get; set; }

    public string? ProductTitle { get; set; }

    [Required(ErrorMessage = "Please select a star rating.")]
    [Range(1, 5, ErrorMessage = "Rating must be between 1 and 5 stars.")]
    public int Rating { get; set; } = 5;

    [MaxLength(1000, ErrorMessage = "Comment must be 1000 characters or fewer.")]
    public string? Comment { get; set; }

    public string? ReturnUrl { get; set; }

    public List<ReviewableItemDto> ReviewableItems { get; set; } = new();
}

public class CouponIndexViewModel
{
    public List<CouponSummaryDto> ActiveCoupons { get; set; } = new();
    public string? CodeInput { get; set; }
    public bool? ValidationSuccess { get; set; }
    public string? ValidationMessage { get; set; }
    public Coupon? ValidatedCoupon { get; set; }
}

public class NotificationIndexViewModel
{
    public List<Notification> Notifications { get; set; } = new();
    public string? ActiveType { get; set; }
    public bool UnreadOnly { get; set; }
    public int UnreadCount { get; set; }
    public int TotalCount { get; set; }
}
