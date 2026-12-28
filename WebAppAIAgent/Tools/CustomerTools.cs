using Microsoft.Extensions.AI;
using System.ComponentModel;
using WebAppAIAgent.Services;

namespace WebAppAIAgent.Tools;

public class CustomerTools : ICustomerTools
{
    private readonly ICustomerService _customerService;
    public CustomerTools(ICustomerService customerService)
    {
        _customerService = customerService;
    }
    [Description("Retrieves all available customer records from the system, including Customer ID, Customer Number, Customer Name, Email Address, Phone Number, Address, City, State, Country, Postal Code, and Active Status. Use this tool when the user asks to view all customers, list customers, get a complete customer overview, or check the total customer records.")]
    public AITool GetAllCustomers()
    {
        return AIFunctionFactory.Create(_customerService.GetAllCustomers);
    }

    [Description("Retrieves detailed customer information using a unique Customer Number. Returns customer details such as Customer ID, Customer Number, Customer Name, Email Address, Phone Number, Address, City, State, Country, Postal Code, and Active Status. Use this tool when the user asks to find, search, or view details of a specific customer using their Customer Number.")]
    public AITool GetCustomerByCustomerNumber()
    {
        return AIFunctionFactory.Create(_customerService.GetCustomerByCustomerNumber);
    }

    [Description("Retrieves detailed customer information using the unique numeric Customer ID. Returns customer details such as Customer Number, Customer Name, Email Address, Phone Number, Address, City, State, Country, Postal Code, and Active Status. Use this tool when the user asks to find or view a specific customer using their Customer ID.")]
    public AITool GetCustomerById()
    {
        return AIFunctionFactory.Create(_customerService.GetCustomerById);
    }
}
