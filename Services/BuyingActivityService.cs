using BusinessObjects.DTOs;
using Repositories;
namespace Services;
public sealed class BuyingActivityService : IBuyingActivityService
{
    private readonly IBuyingActivityRepository _repository;
    public BuyingActivityService(IBuyingActivityRepository repository) => _repository = repository;
    public BuyingActivityPage? GetPage(int buyerId, string? tab, int page) => buyerId <= 0 ? null :
        _repository.GetPage(buyerId, string.Equals(tab, "offers", StringComparison.OrdinalIgnoreCase) ? "offers" : "bids", Math.Max(1, page));
}
