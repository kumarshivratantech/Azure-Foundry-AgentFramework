using WebAppAIAgent.Models;

namespace WebAppAIAgent.Repositories;

public class InventoryRepository : IInventoryRepository
{
    private readonly List<InventoryModel> _inventory = new()
    {
        new InventoryModel
        {
            InventoryId = 1,
            ProductId = "PROD1001",
            ProductName = "Paracetamol 500mg",
            SKU = "MED-PAR-500",
            Category = "Medicine",
            AvailableQuantity = 5000,
            ReservedQuantity = 500,
            ReorderLevel = 1000,
            WarehouseName = "Bangalore Central Warehouse",
            WarehouseLocation = "Bangalore",
            UnitPrice = 25.50m,
            LastUpdated = DateTime.Now,
            IsActive = true
        },
        new InventoryModel
        {
            InventoryId = 2,
            ProductId = "PROD1002",
            ProductName = "Amoxicillin 250mg",
            SKU = "MED-AMX-250",
            Category = "Antibiotic",
            AvailableQuantity = 800,
            ReservedQuantity = 100,
            ReorderLevel = 1000,
            WarehouseName = "Bangalore Central Warehouse",
            WarehouseLocation = "Bangalore",
            UnitPrice = 85.00m,
            LastUpdated = DateTime.Now,
            IsActive = true
        },
        new InventoryModel
        {
            InventoryId = 3,
            ProductId = "PROD1003",
            ProductName = "Vitamin C 500mg",
            SKU = "SUP-VIT-C500",
            Category = "Supplement",
            AvailableQuantity = 3000,
            ReservedQuantity = 200,
            ReorderLevel = 500,
            WarehouseName = "Mumbai Warehouse",
            WarehouseLocation = "Mumbai",
            UnitPrice = 120.00m,
            LastUpdated = DateTime.Now,
            IsActive = true
        },
        new InventoryModel
        {
            InventoryId = 4,
            ProductId = "PROD1004",
            ProductName = "Cetirizine 10mg",
            SKU = "MED-CET-10",
            Category = "Medicine",
            AvailableQuantity = 150,
            ReservedQuantity = 50,
            ReorderLevel = 500,
            WarehouseName = "Delhi Warehouse",
            WarehouseLocation = "Delhi",
            UnitPrice = 35.00m,
            LastUpdated = DateTime.Now,
            IsActive = true
        },
        new InventoryModel
        {
            InventoryId = 5,
            ProductId = "PROD1005",
            ProductName = "Azithromycin 500mg",
            SKU = "MED-AZI-500",
            Category = "Antibiotic",
            AvailableQuantity = 1200,
            ReservedQuantity = 200,
            ReorderLevel = 500,
            WarehouseName = "Pune Warehouse",
            WarehouseLocation = "Pune",
            UnitPrice = 95.00m,
            LastUpdated = DateTime.Now,
            IsActive = true
        },
        new InventoryModel
        {
            InventoryId = 6,
            ProductId = "PROD1006",
            ProductName = "Calcium Tablets",
            SKU = "SUP-CAL-001",
            Category = "Supplement",
            AvailableQuantity = 2000,
            ReservedQuantity = 300,
            ReorderLevel = 500,
            WarehouseName = "Bangalore Central Warehouse",
            WarehouseLocation = "Bangalore",
            UnitPrice = 150.00m,
            LastUpdated = DateTime.Now,
            IsActive = true
        },
        new InventoryModel
        {
            InventoryId = 7,
            ProductId = "PROD1007",
            ProductName = "Ibuprofen 400mg",
            SKU = "MED-IBU-400",
            Category = "Medicine",
            AvailableQuantity = 50,
            ReservedQuantity = 20,
            ReorderLevel = 300,
            WarehouseName = "Mumbai Warehouse",
            WarehouseLocation = "Mumbai",
            UnitPrice = 45.00m,
            LastUpdated = DateTime.Now,
            IsActive = true
        },
        new InventoryModel
        {
            InventoryId = 8,
            ProductId = "PROD1008",
            ProductName = "Cough Syrup 100ml",
            SKU = "MED-COU-100",
            Category = "Medicine",
            AvailableQuantity = 750,
            ReservedQuantity = 100,
            ReorderLevel = 200,
            WarehouseName = "Delhi Warehouse",
            WarehouseLocation = "Delhi",
            UnitPrice = 65.00m,
            LastUpdated = DateTime.Now,
            IsActive = true
        },
        new InventoryModel
        {
            InventoryId = 9,
            ProductId = "PROD1009",
            ProductName = "Vitamin D3 Capsules",
            SKU = "SUP-VIT-D3",
            Category = "Supplement",
            AvailableQuantity = 400,
            ReservedQuantity = 50,
            ReorderLevel = 500,
            WarehouseName = "Pune Warehouse",
            WarehouseLocation = "Pune",
            UnitPrice = 180.00m,
            LastUpdated = DateTime.Now,
            IsActive = true
        },
        new InventoryModel
        {
            InventoryId = 10,
            ProductId = "PROD1010",
            ProductName = "ORS Powder",
            SKU = "MED-ORS-001",
            Category = "Medicine",
            AvailableQuantity = 2500,
            ReservedQuantity = 300,
            ReorderLevel = 500,
            WarehouseName = "Bangalore Central Warehouse",
            WarehouseLocation = "Bangalore",
            UnitPrice = 20.00m,
            LastUpdated = DateTime.Now,
            IsActive = true
        }
    };

    public List<InventoryModel> GetAllInventory()
    {
        return _inventory;
    }

    public InventoryModel? GetInventoryByProductId(string productId)
    {
        return _inventory.FirstOrDefault(
            x => x.ProductId.Equals(
                productId,
                StringComparison.OrdinalIgnoreCase));
    }

    public InventoryModel? GetInventoryBySKU(string sku)
    {
        return _inventory.FirstOrDefault(
            x => x.SKU.Equals(
                sku,
                StringComparison.OrdinalIgnoreCase));
    }

    public List<InventoryModel> GetLowStockInventory()
    {
        return _inventory
            .Where(x => x.AvailableQuantity <= x.ReorderLevel)
            .ToList();
    }

    public List<InventoryModel> GetInventoryByWarehouse(string warehouseName)
    {
        return _inventory
            .Where(x => x.WarehouseName.Contains(
                warehouseName,
                StringComparison.OrdinalIgnoreCase))
            .ToList();
    }
}
