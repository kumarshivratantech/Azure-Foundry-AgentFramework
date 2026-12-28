using Microsoft.Extensions.AI;

namespace WebAppAIAgent.Tools;

public interface IInventoryTools
{
    AITool GetAllInventory();
    AITool GetInventoryByProductId();
    AITool GetInventoryBySKU();
    AITool GetLowStockInventory();
    AITool GetInventoryByWarehouse();
}
