using WebAppAIAgent.Models;

namespace WebAppAIAgent.Services;

public interface IOrderService
{
    OrderModel? GetOrderStatus(string orderNumber);
    List<OrderModel> GetAllOrder();
    Task<string> GetOrderShipping(string orderNumber);
    Task<string> GetItemInventory(string itemNumber);
}
