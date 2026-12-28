using WebAppAIAgent.Models;

namespace WebAppAIAgent.Repositories;

public interface IShippingRepository
{
    List<ShippingModel> GetAllShippingData();
    ShippingModel? GetShippingWithOrderNumber(string orderNumber);
    List<ShippingModel> GetShippingWithCustomer(string customerName);
    ShippingModel? GetShippingWithTrackingNumber(string trackingNumber);
}
