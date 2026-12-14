using Services;
namespace CloneEbay.Web.Background;
public sealed class OfferExpiryWorker : BackgroundService
{
    private readonly IServiceScopeFactory _scopes;
    private readonly ILogger<OfferExpiryWorker> _logger;
    public OfferExpiryWorker(IServiceScopeFactory scopes, ILogger<OfferExpiryWorker> logger)
    { _scopes = scopes; _logger = logger; }
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        using var timer = new PeriodicTimer(TimeSpan.FromSeconds(15));
        while (await timer.WaitForNextTickAsync(stoppingToken))
        {
            try
            {
                using var scope = _scopes.CreateScope();
                var offers = scope.ServiceProvider.GetRequiredService<IOfferService>();
                foreach (var id in offers.GetDueProducts())
                {
                    if (stoppingToken.IsCancellationRequested) break;
                    try { offers.ExpireProduct(id); }
                    catch (Exception ex) { _logger.LogWarning(ex, "Offer expiry for product {ProductId} failed; retry next sweep.", id); }
                }
            }
            catch (Exception ex) { _logger.LogWarning(ex, "Offer expiry sweep failed."); }
        }
    }
}
