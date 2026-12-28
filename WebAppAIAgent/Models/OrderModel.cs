namespace WebAppAIAgent.Models;

public record OrderModel(
    string OrderNumber,
    string CustomerNumber,
    decimal ItemTotals,
    string DeliveryAddress,
    string Status
    );

