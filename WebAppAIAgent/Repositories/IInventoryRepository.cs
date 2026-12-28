using WebAppAIAgent.Models;

namespace WebAppAIAgent.Repositories;

public interface IInventoryRepository
{
    List<InventoryModel> GetAllInventory();
    InventoryModel? GetInventoryByProductId(string productId);
    InventoryModel? GetInventoryBySKU(string sku);
    List<InventoryModel> GetInventoryByWarehouse(string warehouseName);
    List<InventoryModel> GetLowStockInventory();
}