using System.ComponentModel.DataAnnotations;
using BusinessObjects.Models;

namespace CloneEbay.Web.ViewModels;

public class PaymentPageViewModel
{
    public Order? SelectedOrder { get; set; }
    public List<Order> PendingOrders { get; set; } = new();
    public List<Payment> PaymentHistory { get; set; } = new();
    public string SelectedMethod { get; set; } = "PayPal";
}

public class ReturnIndexViewModel
{
    public List<ReturnRequest> ReturnRequests { get; set; } = new();
    public List<Order> EligibleOrders { get; set; } = new();
}

public class CreateReturnViewModel
{
    [Required(ErrorMessage = "Please select an order.")]
    [Range(1, int.MaxValue, ErrorMessage = "Please select a valid order.")]
    public int OrderId { get; set; }

    [Required(ErrorMessage = "Please enter a reason for your return request.")]
    [StringLength(1000, MinimumLength = 5, ErrorMessage = "Reason must be between 5 and 1000 characters.")]
    public string Reason { get; set; } = "";

    public List<Order> EligibleOrders { get; set; } = new();
}
