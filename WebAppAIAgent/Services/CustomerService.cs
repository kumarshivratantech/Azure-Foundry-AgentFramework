using WebAppAIAgent.Models;
using WebAppAIAgent.Repositories;

namespace WebAppAIAgent.Services;

public class CustomerService : ICustomerService
{
    private readonly ICustomerRepository _customerRepository;

    public CustomerService(ICustomerRepository customerRepository)
    {
        _customerRepository = customerRepository;
    }
    public List<CustomerModel> GetAllCustomers()
    {
        return _customerRepository.GetAllCustomers();
    }

    public CustomerModel? GetCustomerByCustomerNumber(string customerNumber)
    {
        return _customerRepository.GetCustomerByCustomerNumber(customerNumber);
    }

    public CustomerModel? GetCustomerById(int customerId)
    {
        return _customerRepository.GetCustomerById(customerId);
    }
}
