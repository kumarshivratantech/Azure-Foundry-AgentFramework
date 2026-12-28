using WebAppAIAgent.Models;
using WebAppAIAgent.Repositories;

namespace WebAppAIAgent.Services;

public class OrderService : IOrderService
{
    private readonly IOrderRepository _orderRepository;

    public OrderService(IOrderRepository orderRepository)
    {
        _orderRepository = orderRepository;
    }

    public List<OrderModel> GetAllOrder()
    {
        return _orderRepository.GetAllOrders();
    }

    public Task<string> GetItemInventory(string itemNumber)
    {
        throw new NotImplementedException();
    }

    public Task<string> GetOrderShipping(string orderNumber)
    {
        throw new NotImplementedException();
    }

    public OrderModel? GetOrderStatus(string orderNumber)
    {
        return _orderRepository.GetOrderByOrderId(orderNumber);
    }
}
