using Microsoft.Extensions.AI;

namespace WebAppAIAgent.Tools;

public interface IOrderTools
{
    AITool GetOrderByOrderId();
    AITool GetAllOrder();
    AITool GetOrderShipping();
    AITool GetItemInventory();
}
