using BusinessObjects.DTOs;
using DataAccessLayer;
namespace Repositories;
public sealed class BuyingActivityRepository : IBuyingActivityRepository
{
    public BuyingActivityPage? GetPage(int buyerId, string tab, int page) =>
        BuyingActivityDAO.Instance.GetPage(buyerId, tab, page);
}
