namespace WebAppAIAgent.Models;

public class InventoryModel
{
    public int InventoryId { get; set; }

    public string ProductId { get; set; } = string.Empty;

    public string ProductName { get; set; } = string.Empty;

    public string SKU { get; set; } = string.Empty;

    public string Category { get; set; } = string.Empty;

    public int AvailableQuantity { get; set; }

    public int ReservedQuantity { get; set; }

    public int ReorderLevel { get; set; }

    public string WarehouseName { get; set; } = string.Empty;

    public string WarehouseLocation { get; set; } = string.Empty;

    public decimal UnitPrice { get; set; }

    public DateTime LastUpdated { get; set; }

    public bool IsActive { get; set; }
}
