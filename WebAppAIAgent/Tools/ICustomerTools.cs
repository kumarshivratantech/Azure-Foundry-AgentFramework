using Microsoft.Extensions.AI;

namespace WebAppAIAgent.Tools;

public interface ICustomerTools
{
    AITool GetAllCustomers();
    AITool GetCustomerByCustomerNumber();
    AITool GetCustomerById();
}
