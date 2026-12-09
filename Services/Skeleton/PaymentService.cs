using BusinessObjects.DTOs;
using BusinessObjects.Models;
using Repositories;

namespace Services;

/// <summary>Simulated payment (PayPal, COD) through the IPaymentGateway plug-ins. Owner: Member 4.
/// Rules: controllers call this service only; this service calls repositories only (never DbContext).</summary>
public class PaymentService : IPaymentService
{
    private readonly IPaymentRepository _paymentRepository;

    public PaymentService(IPaymentRepository paymentRepository)
    {
        _paymentRepository = paymentRepository;
    }

    public ServiceResult<Payment> Pay(int orderId, int userId, string method)
        => throw new NotImplementedException("TODO (Member 4): implement Pay");
}
