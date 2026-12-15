using Microsoft.Extensions.Options;
using Services.Email;

namespace CloneEbay.Web.Background;

public sealed class OrderEmailWorker : BackgroundService
{
    private readonly IServiceScopeFactory _scopes;
    private readonly ILogger<OrderEmailWorker> _logger;
    private readonly EmailSettings _settings;
    public OrderEmailWorker(IServiceScopeFactory scopes, ILogger<OrderEmailWorker> logger, IOptions<EmailSettings> settings)
    { _scopes = scopes; _logger = logger; _settings = settings.Value; }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        // Match the application's singleton SMTP settings. When disabled, leave rows queued.
        if (!_settings.Enabled) return;
        using var timer = new PeriodicTimer(TimeSpan.FromSeconds(5));
        while (await timer.WaitForNextTickAsync(stoppingToken))
        {
            try
            {
                using var scope = _scopes.CreateScope();
                var mail = scope.ServiceProvider.GetRequiredService<IOrderEmailService>();
                foreach (var id in mail.GetQueuedIds(5))
                {
                    if (stoppingToken.IsCancellationRequested) break;
                    try { mail.Dispatch(id); }
                    catch (Exception ex) { _logger.LogWarning(ex, "Order email dispatch for order {OrderId} failed; verify outbox status before retrying.", id); }
                }
            }
            catch (Exception ex) { _logger.LogWarning(ex, "Order email queue sweep failed."); }
        }
    }
}
