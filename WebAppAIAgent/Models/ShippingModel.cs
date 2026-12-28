namespace WebAppAIAgent.Models;

public class ShippingModel
{
    public int ShippingId { get; set; }

    public required string OrderNumber { get; set; }

    public required string CustomerName { get; set; }

    public required string ShippingAddress { get; set; }

    public required string City { get; set; }

    public required string State { get; set; }

    public required string Pincode { get; set; }

    public required string CourierName { get; set; }

    public required string TrackingNumber { get; set; }

    public required string ShippingStatus { get; set; }

    public DateOnly ShippedDate { get; set; }

    public DateOnly? ExpectedDeliveryDate { get; set; }

    public DateOnly? DeliveredDate { get; set; }
}
