using Services;
namespace CloneEbay.Web.Background;

// Runs only while the ASP.NET application is running. On restart catches up expired listings.
public sealed class AuctionClosingWorker : BackgroundService
{
    private readonly IServiceScopeFactory _scopes;
    private readonly ILogger<AuctionClosingWorker> _logger;
    public AuctionClosingWorker(IServiceScopeFactory scopes, ILogger<AuctionClosingWorker> logger)
    { _scopes = scopes; _logger = logger; }
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        using var timer = new PeriodicTimer(TimeSpan.FromSeconds(5));
        while (await timer.WaitForNextTickAsync(stoppingToken))
        {
            try
            {
                using var scope = _scopes.CreateScope();
                var service = scope.ServiceProvider.GetRequiredService<IBidService>();
                foreach (int id in service.GetDueAuctions())
                {
                    if (stoppingToken.IsCancellationRequested) break;
                    try { service.CloseIfDue(id); }
                    catch (Exception ex) { _logger.LogWarning(ex, "Auction {ProductId} closure failed; retry next sweep.", id); }
                }
            }
            catch (Exception ex) { _logger.LogWarning(ex, "Auction closing sweep failed."); }
        }
    }
}

