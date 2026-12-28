using WebAppAIAgent.Models;
using WebAppAIAgent.Repositories;

namespace WebAppAIAgent.Services;

public class InventoryService : IInventoryService
{
    private readonly IInventoryRepository _inventoryRepository;

    public InventoryService(IInventoryRepository inventoryRepository)
    {
        _inventoryRepository = inventoryRepository;
    }
    public List<InventoryModel> GetAllInventory()
    {
        return _inventoryRepository.GetAllInventory();
    }

    public InventoryModel? GetInventoryByProductId(string productId)
    {
        return _inventoryRepository.GetInventoryByProductId(productId);
    }

    public InventoryModel? GetInventoryBySKU(string sku)
    {
        return _inventoryRepository.GetInventoryBySKU(sku);
    }

    public List<InventoryModel> GetInventoryByWarehouse(string warehouseName)
    {
        return _inventoryRepository.GetInventoryByWarehouse(warehouseName);
    }

    public List<InventoryModel> GetLowStockInventory()
    {
        return _inventoryRepository.GetLowStockInventory();
    }
}
