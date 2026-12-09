using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace Services.Integration;

/// <summary>
/// SKELETON (Group 4): periodically cancels orders that were not paid before Order.PaymentDeadline.
/// Today it only wakes up and logs; implement the cancel logic through IOrderService / IOrderRepository.
/// </summary>
public class OrderTimeoutBackgroundService : BackgroundService
{
    private static readonly TimeSpan Interval = TimeSpan.FromMinutes(5);
    private readonly ILogger<OrderTimeoutBackgroundService> _logger;

    public OrderTimeoutBackgroundService(ILogger<OrderTimeoutBackgroundService> logger)
    {
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        while (!stoppingToken.IsCancellationRequested)
        {
            _logger.LogDebug("Order timeout check - not implemented yet (Group 4)");
            // TODO (Group 4): cancel orders with Status = 'PendingPayment' and PaymentDeadline < now
            try
            {
                await Task.Delay(Interval, stoppingToken);
            }
            catch (TaskCanceledException)
            {
                break;
            }
        }
    }
}
