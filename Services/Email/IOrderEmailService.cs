namespace Services.Email;

public interface IOrderEmailService
{
    List<int> GetQueuedIds(int limit);
    void Dispatch(int orderId);
}
