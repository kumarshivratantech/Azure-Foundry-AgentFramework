using WebAppAIAgent.Models;

namespace WebAppAIAgent.Repositories;

public interface IOrderRepository
{
    List<OrderModel> GetAllOrders();
    OrderModel? GetOrderByOrderId(string orderNumber);
}
