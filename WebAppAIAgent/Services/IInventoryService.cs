using WebAppAIAgent.Models;

namespace WebAppAIAgent.Services;

public interface IInventoryService
{
    List<InventoryModel> GetAllInventory();
    InventoryModel? GetInventoryByProductId(string productId);
    InventoryModel? GetInventoryBySKU(string sku);
    List<InventoryModel> GetLowStockInventory();
    List<InventoryModel> GetInventoryByWarehouse(string warehouseName);
}
