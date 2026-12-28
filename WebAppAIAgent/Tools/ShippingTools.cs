using Microsoft.Extensions.AI;
using System.ComponentModel;
using WebAppAIAgent.Repositories;

namespace WebAppAIAgent.Tools;

public class ShippingTools : IShippingTools
{
    private readonly IShippingRepository _shippingRepository;
    public ShippingTools(IShippingRepository shippingRepository)
    {
        _shippingRepository = shippingRepository;
    }

    [Description("Retrieves all available shipping records from the system. Returns complete shipping information, including Order Number, Customer Number, Customer Name, Shipping Address, Courier Name, Tracking Number, Shipping Status, Shipped Date, and Expected Delivery Date. Use this tool when the user asks to see all shipments, list all shipping records, get an overview of shipments, or check the overall shipping status.")]
    public AITool GetAllShippingData()
    {
        return AIFunctionFactory.Create(_shippingRepository.GetAllShippingData);
    }

    [Description("Retrieves shipping information using a unique Order Number. Use this tool when the user asks about the shipment status, courier details, tracking number, shipping address, or expected delivery date for a particular order. Requires an Order Number as input.")]
    public AITool GetShippingWithOrderNumber()
    {
        return AIFunctionFactory.Create(_shippingRepository.GetShippingWithOrderNumber);
    }

    [Description("Retrieves all shipping information associated with a specific Customer Number. Use this tool when the user asks to find shipments, track orders, or view shipping history for a particular customer. Requires a Customer Number as input.")]
    public AITool GetShippingWithCustomer()
    {
        return AIFunctionFactory.Create(_shippingRepository.GetShippingWithCustomer);
    }

    [Description("Retrieves shipping information using a unique Tracking Number. Use this tool when the user wants to track a shipment, check delivery progress, find the current shipping status, or get the expected delivery date using a tracking number. Requires a Tracking Number as input.")]
    public AITool GetShippingWithTrackingNumber()
    {
        return AIFunctionFactory.Create(_shippingRepository.GetShippingWithTrackingNumber);
    }
}
