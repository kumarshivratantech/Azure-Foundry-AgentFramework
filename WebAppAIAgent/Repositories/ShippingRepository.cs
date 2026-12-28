using WebAppAIAgent.Models;

namespace WebAppAIAgent.Repositories;

public class ShippingRepository : IShippingRepository
{
    public List<ShippingModel> GetAllShippingData()
    {
        return
        [
            new ShippingModel
            {
                ShippingId = 1,
                OrderNumber = "ORD001",
                CustomerName = "Rahul Sharma",
                ShippingAddress = "Whitefield",
                City = "Bangalore",
                State = "Karnataka",
                Pincode = "560066",
                CourierName = "BlueDart",
                TrackingNumber = "BD123456789",
                ShippingStatus = "In Transit",
                ShippedDate = new DateOnly(2026, 12, 25),
                ExpectedDeliveryDate = new DateOnly(2026, 12, 30)
            },

            new ShippingModel
            {
                ShippingId = 2,
                OrderNumber = "ORD002",
                CustomerName = "Amit Kumar",
                ShippingAddress = "Sector 62",
                City = "Noida",
                State = "Uttar Pradesh",
                Pincode = "201309",
                CourierName = "Delhivery",
                TrackingNumber = "DL987654321",
                ShippingStatus = "Delivered",
                ShippedDate = new DateOnly(2026, 12, 20),
                ExpectedDeliveryDate = new DateOnly(2026, 12, 24),
                DeliveredDate = new DateOnly(2026, 12, 23)
            },

            new ShippingModel
            {
                ShippingId = 3,
                OrderNumber = "ORD003",
                CustomerName = "Priya Singh",
                ShippingAddress = "Andheri West",
                City = "Mumbai",
                State = "Maharashtra",
                Pincode = "400053",
                CourierName = "DTDC",
                TrackingNumber = "DT456789123",
                ShippingStatus = "Processing",
                ShippedDate = new DateOnly(2026, 12, 27),
                ExpectedDeliveryDate = new DateOnly(2027, 1, 2)
            },

            new ShippingModel
            {
                ShippingId = 4,
                OrderNumber = "ORD004",
                CustomerName = "Vikash Verma",
                ShippingAddress = "Salt Lake",
                City = "Kolkata",
                State = "West Bengal",
                Pincode = "700091",
                CourierName = "BlueDart",
                TrackingNumber = "BD789123456",
                ShippingStatus = "Out for Delivery",
                ShippedDate = new DateOnly(2026, 12, 26),
                ExpectedDeliveryDate = new DateOnly(2026, 12, 28)
            },

            new ShippingModel
            {
                ShippingId = 5,
                OrderNumber = "ORD005",
                CustomerName = "Neha Gupta",
                ShippingAddress = "Hinjewadi",
                City = "Pune",
                State = "Maharashtra",
                Pincode = "411057",
                CourierName = "Delhivery",
                TrackingNumber = "DL123789456",
                ShippingStatus = "Shipped",
                ShippedDate = new DateOnly(2026, 12, 27),
                ExpectedDeliveryDate = new DateOnly(2026, 12, 31)
            }
        ];
    }

    public ShippingModel? GetShippingWithOrderNumber(string orderNumber)
    {
        return GetAllShippingData().FirstOrDefault(m => m.OrderNumber == orderNumber);
    }

    public List<ShippingModel> GetShippingWithCustomer(string customerName)
    {
        return GetAllShippingData().Where(m => m.CustomerName == customerName).ToList();
    }

    public ShippingModel? GetShippingWithTrackingNumber(string trackingNumber)
    {
        return GetAllShippingData().FirstOrDefault(m => m.TrackingNumber == trackingNumber);
    }
}
