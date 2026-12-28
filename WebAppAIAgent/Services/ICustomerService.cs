using WebAppAIAgent.Models;

namespace WebAppAIAgent.Services;

public interface ICustomerService
{
    List<CustomerModel> GetAllCustomers();
    CustomerModel? GetCustomerByCustomerNumber(string customerNumber);
    CustomerModel? GetCustomerById(int customerId);
}
