using BusinessObjects.DTOs;
using BusinessObjects.Models;

namespace Services;

/// <summary>Simulated payment (PayPal, COD) through the IPaymentGateway plug-ins. Owner: Member 4.</summary>
public interface IPaymentService
{
    ServiceResult<Payment> Pay(int orderId, int userId, string method);
}
