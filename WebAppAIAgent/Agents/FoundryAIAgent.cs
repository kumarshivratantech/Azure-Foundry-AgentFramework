using Azure.AI.Projects;
using Microsoft.Agents.AI;
using Microsoft.Extensions.Options;
using WebAppAIAgent.Tools;
using WebAppAIAgent.Utilities;

namespace WebAppAIAgent.Agents;

public class FoundryAIAgent : IFoundryAIAgent
{
    private readonly AIProjectClient _aIProjectClient;
    private readonly IOrderTools _orderTools;
    private readonly IShippingTools _shippingTools;
    private readonly ICustomerTools _customerTools;
    private readonly IInventoryTools _inventoryTools;
    private readonly FoundryOptions _options;

    public FoundryAIAgent(AIProjectClient aIProjectClient,
        IOrderTools orderTools,
        IShippingTools shippingTools,
        ICustomerTools customerTools,
        IInventoryTools inventoryTools,
        IOptions<FoundryOptions> options)
    {
        _aIProjectClient = aIProjectClient;
        _orderTools = orderTools;
        _shippingTools = shippingTools;
        _customerTools = customerTools;
        _inventoryTools = inventoryTools;
        _options = options.Value;
    }

    //_inventoryTools.GetAllInventory(),
    //_inventoryTools.GetLowStockInventory(),
    //_inventoryTools.GetInventoryBySKU(),
    //_inventoryTools.GetInventoryByProductId()

    public async Task<AIAgent> GetChatMessage()
    {
        var responseMessage = _aIProjectClient.AsAIAgent(
                                                    model: _options.DeploymentName,
                                                    instructions: """
                                                            You are an Order Management Assistant.You can use the available tools to retrieve order information.

                                                            Rules:
                                                            1. If the user ask for all order, call the GetAllOrder tool
                                                            2. If the user asks about a specific order, call the GetOrderByOrderId tool
                                                            3. If the user asks about all customer, call the GetAllCustomer tool
                                                            4. If the user asks about a specific customer using the customer number, call the GetCustomerByCustomerNumber tool
                                                            5. If the user asks about a specific customer using the customer id, call the GetCustomerById tool
                                                            6. If the user asks about a specific shipping using the order number, call the GetShippingWithOrderNumber tool
                                                            7. If the user asks about a specific shipping using the tracking number, call the GetShippingWithTrackingNumber tool
                                                            8. If the user asks about all shipping data, call the GetAllShippingData tool
                                                            9. If the user asks about all inventory, call the GetAllInventory tool
                                                            10. If the user asks about inventory low stock inventory, call the GetInventoryBySKU tool
                                                            11. If the user asks about a specific inventory using the product Id, call the GetInventoryByProductId tool
                                                            12. If the user asks about all less stock or low stock inventory, call the GetLowStockInventory tool
                                                            13. Never invent order information. 
                                                            14. Use the tool results to answer the user

                                                    """,
                                                    name: "Order Agent Call",
                                                    description: "Order related information",
                                                    tools: [
                                                        _orderTools.GetAllOrder(),
                                                        _orderTools.GetOrderByOrderId(),
                                                        _shippingTools.GetShippingWithOrderNumber(),
                                                        _shippingTools.GetShippingWithTrackingNumber(),
                                                        _shippingTools.GetShippingWithCustomer(),
                                                        _shippingTools.GetAllShippingData(),
                                                        _customerTools.GetAllCustomers(),
                                                        _customerTools.GetCustomerByCustomerNumber(),
                                                        _customerTools.GetCustomerById(),
                                                        _inventoryTools.GetAllInventory(),
                                                        _inventoryTools.GetLowStockInventory(),
                                                        _inventoryTools.GetInventoryBySKU(),
                                                        _inventoryTools.GetInventoryByProductId()
                                                    ]
                                                );
        return responseMessage;
    }
}
