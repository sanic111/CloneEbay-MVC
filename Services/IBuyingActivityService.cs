using BusinessObjects.DTOs;
namespace Services;
public interface IBuyingActivityService
{
    BuyingActivityPage? GetPage(int buyerId, string? tab, int page);
}
