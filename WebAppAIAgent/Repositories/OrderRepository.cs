using WebAppAIAgent.Models;

namespace WebAppAIAgent.Repositories;

public class OrderRepository : IOrderRepository
{
    public List<OrderModel> GetAllOrders()
    {
        var orders = new List<OrderModel>
            {
                new("ORD001", "C001", 2500.00m, "Bangalore, Karnataka","Pending"),
                new("ORD002", "C002", 4500.50m, "Delhi, India", "Order Placed"),
                new("ORD003", "C003", 1200.75m, "Mumbai, Maharashtra", "Shipped"),
                new("ORD004", "C004", 3200.00m, "Hyderabad, Telangana", "Out of Delivery"),
                new("ORD005", "C005", 5500.25m, "Pune, Maharashtra", "Pending")
            };
        return orders;
    }

    public OrderModel? GetOrderByOrderId(string orderNumber)
    {
        return GetAllOrders().FirstOrDefault(m => m.OrderNumber == orderNumber);
    }
}
