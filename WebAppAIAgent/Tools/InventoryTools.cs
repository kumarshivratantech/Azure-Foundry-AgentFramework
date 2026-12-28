using Microsoft.Extensions.AI;
using System.ComponentModel;
using WebAppAIAgent.Services;

namespace WebAppAIAgent.Tools;

public class InventoryTools : IInventoryTools
{
    private readonly IInventoryService _inventoryService;
    public InventoryTools(IInventoryService inventoryService)
    {
        _inventoryService = inventoryService;
    }

    [Description("Retrieves all available inventory records from the system, including Product ID, Product Name, SKU, Category, Available Quantity, Reserved Quantity, Reorder Level, Warehouse Name, Warehouse Location, Unit Price, and Last Updated Date. Use this tool when the user asks to view all inventory records, list all products, check available stock, or get a complete inventory overview.")]
    public AITool GetAllInventory()
    {
        return AIFunctionFactory.Create(_inventoryService.GetAllInventory);
    }

    [Description("Retrieves inventory details using a unique Product ID. Returns product information, SKU, category, available quantity, reserved quantity, reorder level, warehouse details, and unit price. Use this tool when the user asks to check stock availability or retrieve inventory details for a specific Product ID.")]
    public AITool GetInventoryByProductId()
    {
        return AIFunctionFactory.Create(_inventoryService.GetInventoryByProductId);
    }

    [Description("Retrieves inventory details using a unique SKU (Stock Keeping Unit). Returns product name, Product ID, category, available quantity, reserved quantity, reorder level, warehouse information, and unit price. Use this tool when the user asks to search for a product, check stock availability, or retrieve product details using its SKU.")]
    public AITool GetInventoryBySKU()
    {
        return AIFunctionFactory.Create(_inventoryService.GetInventoryBySKU);
    }

    [Description("Retrieves all inventory records available in a specific warehouse using the Warehouse Name. Returns product details, SKU, available quantity, reserved quantity, reorder level, and warehouse location. Use this tool when the user asks to view warehouse inventory, check stock at a particular warehouse, or find products available at a specific warehouse.")]
    public AITool GetInventoryByWarehouse()
    {
        return AIFunctionFactory.Create(_inventoryService.GetInventoryByWarehouse);
    }

    [Description("Retrieves all inventory items where the available quantity is less than or equal to the configured reorder level. Use this tool when the user asks to identify low-stock products, find products that need replenishment, check inventory shortages, or generate a list of items requiring restocking.")]
    public AITool GetLowStockInventory()
    {
        return AIFunctionFactory.Create(_inventoryService.GetLowStockInventory);
    }
}
