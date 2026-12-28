using WebAppAIAgent.Models;

namespace WebAppAIAgent.Repositories;

public interface ICustomerRepository
{
    List<CustomerModel> GetAllCustomers();
    CustomerModel? GetCustomerByCustomerNumber(string customerNumber);
    CustomerModel? GetCustomerById(int customerId);
}
