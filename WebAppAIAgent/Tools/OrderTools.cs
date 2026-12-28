using Microsoft.Extensions.AI;
using System.ComponentModel;
using WebAppAIAgent.Repositories;

namespace WebAppAIAgent.Tools;

public class OrderTools : IOrderTools
{
    private readonly IOrderRepository _orderRepository;

    public OrderTools(IOrderRepository orderRepository)
    {
        _orderRepository = orderRepository;
    }

    [Description("Retrieves order details. Use this tool when the user asks about an order, its status, or order information.")]
    public AITool GetOrderByOrderId()
    {
        return AIFunctionFactory.Create(_orderRepository.GetOrderByOrderId);
    }

    public AITool GetOrderShipping()
    {
        throw new NotImplementedException();
    }

    public AITool GetItemInventory()
    {
        throw new NotImplementedException();
    }

    [Description("Retrieves a list of all available orders. Use this tool when the user asks to see all orders or wants an overview of available orders.")]
    public AITool GetAllOrder()
    {
        return AIFunctionFactory.Create(_orderRepository.GetAllOrders);
    }
}
