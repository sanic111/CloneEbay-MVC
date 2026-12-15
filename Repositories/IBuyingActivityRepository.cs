using BusinessObjects.DTOs;
namespace Repositories;
public interface IBuyingActivityRepository
{
    BuyingActivityPage? GetPage(int buyerId, string tab, int page);
}
