using Microsoft.Extensions.AI;

namespace WebAppAIAgent.Tools;

public interface IShippingTools
{
    AITool GetAllShippingData();
    AITool GetShippingWithOrderNumber();
    AITool GetShippingWithCustomer();
    AITool GetShippingWithTrackingNumber();
}
