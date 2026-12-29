using Microsoft.Extensions.AI;
using WebAppAIAgent.Enums;
using WebAppAIAgent.Tools;

namespace WebAppAIAgent.Agents;

public class SupervisorAgent : ISupervisorAgent
{
    private readonly IOrderTools _orderTools;
    private readonly IShippingTools _shippingTools;
    private readonly ICustomerTools _customerTools;
    private readonly IInventoryTools _inventoryTools;

    public SupervisorAgent(IOrderTools orderTools,
        IShippingTools shippingTools,
        ICustomerTools customerTools,
        IInventoryTools inventoryTools
        )
    {
        _orderTools = orderTools;
        _shippingTools = shippingTools;
        _customerTools = customerTools;
        _inventoryTools = inventoryTools;
    }
    public AITool[] GetAllAIAgent()
    {
        List<AITool> listOfAITools = new();

        listOfAITools.Add(_orderTools.GetAllOrder());
        listOfAITools.Add(_orderTools.GetOrderByOrderId());
        listOfAITools.Add(_shippingTools.GetShippingWithOrderNumber());
        listOfAITools.Add(_shippingTools.GetShippingWithTrackingNumber());
        listOfAITools.Add(_shippingTools.GetShippingWithCustomer());
        listOfAITools.Add(_shippingTools.GetAllShippingData());
        listOfAITools.Add(_customerTools.GetAllCustomers());
        listOfAITools.Add(_customerTools.GetCustomerByCustomerNumber());
        listOfAITools.Add(_customerTools.GetCustomerById());
        listOfAITools.Add(_inventoryTools.GetAllInventory());
        listOfAITools.Add(_inventoryTools.GetLowStockInventory());
        listOfAITools.Add(_inventoryTools.GetInventoryBySKU());
        listOfAITools.Add(_inventoryTools.GetInventoryByProductId());

        return listOfAITools.ToArray<AITool>();
    }

    public AITool[] GetRequiredTool(List<IntentParserEnum> intentParserEnums)
    {
        List<AITool> listOfAITools = new();

        foreach (var intentParserEnum in intentParserEnums)
        {
            switch (intentParserEnum)
            {
                case IntentParserEnum.Order:
                    listOfAITools.Add(_orderTools.GetAllOrder());
                    listOfAITools.Add(_orderTools.GetOrderByOrderId());
                    break;

                case IntentParserEnum.Customer:
                    listOfAITools.Add(_customerTools.GetAllCustomers());
                    listOfAITools.Add(_customerTools.GetCustomerByCustomerNumber());
                    listOfAITools.Add(_customerTools.GetCustomerById());
                    break;

                case IntentParserEnum.Shipping:
                    listOfAITools.Add(_shippingTools.GetShippingWithOrderNumber());
                    listOfAITools.Add(_shippingTools.GetShippingWithTrackingNumber());
                    listOfAITools.Add(_shippingTools.GetShippingWithCustomer());
                    listOfAITools.Add(_shippingTools.GetAllShippingData());
                    break;

                case IntentParserEnum.Inventory:
                    listOfAITools.Add(_inventoryTools.GetAllInventory());
                    listOfAITools.Add(_inventoryTools.GetLowStockInventory());
                    listOfAITools.Add(_inventoryTools.GetInventoryBySKU());
                    listOfAITools.Add(_inventoryTools.GetInventoryByProductId());
                    break;
            }
        }

        return listOfAITools.ToArray<AITool>();
    }
}

