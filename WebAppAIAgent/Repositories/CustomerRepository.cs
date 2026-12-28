using WebAppAIAgent.Models;

namespace WebAppAIAgent.Repositories;

public class CustomerRepository : ICustomerRepository
{
    private readonly List<CustomerModel> _customers = new()
    {
        new CustomerModel
        {
            CustomerId = 1,
            CustomerNumber = "CUST1001",
            CustomerName = "Rahul Sharma",
            Email = "rahul@gmail.com",
            PhoneNumber = "9876543210",
            Address = "MG Road",
            City = "Bangalore",
            State = "Karnataka",
            Country = "India",
            PostalCode = "560001",
            CreatedDate = DateTime.Now.AddMonths(-6),
            IsActive = true
        },
        new CustomerModel
        {
            CustomerId = 2,
            CustomerNumber = "CUST1002",
            CustomerName = "Amit Verma",
            Email = "amit@gmail.com",
            PhoneNumber = "9876543211",
            Address = "Connaught Place",
            City = "New Delhi",
            State = "Delhi",
            Country = "India",
            PostalCode = "110001",
            CreatedDate = DateTime.Now.AddMonths(-4),
            IsActive = true
        },
        new CustomerModel
        {
            CustomerId = 3,
            CustomerNumber = "CUST1003",
            CustomerName = "Priya Singh",
            Email = "priya@gmail.com",
            PhoneNumber = "9876543212",
            Address = "Hinjewadi",
            City = "Pune",
            State = "Maharashtra",
            Country = "India",
            PostalCode = "411057",
            CreatedDate = DateTime.Now.AddMonths(-3),
            IsActive = true
        },
        new CustomerModel
        {
            CustomerId = 4,
            CustomerNumber = "CUST1004",
            CustomerName = "Vikash Kumar",
            Email = "vikash@gmail.com",
            PhoneNumber = "9876543213",
            Address = "Boring Road",
            City = "Patna",
            State = "Bihar",
            Country = "India",
            PostalCode = "800001",
            CreatedDate = DateTime.Now.AddMonths(-2),
            IsActive = true
        },
        new CustomerModel
        {
            CustomerId = 5,
            CustomerNumber = "CUST1005",
            CustomerName = "Neha Gupta",
            Email = "neha@gmail.com",
            PhoneNumber = "9876543214",
            Address = "Salt Lake",
            City = "Kolkata",
            State = "West Bengal",
            Country = "India",
            PostalCode = "700091",
            CreatedDate = DateTime.Now.AddMonths(-1),
            IsActive = false
        }
    };

    public List<CustomerModel> GetAllCustomers()
    {
        return _customers;
    }

    public CustomerModel? GetCustomerByCustomerNumber(string customerNumber)
    {
        return _customers.FirstOrDefault(
            x => x.CustomerNumber.Equals(
                customerNumber,
                StringComparison.OrdinalIgnoreCase));
    }

    public CustomerModel? GetCustomerById(int customerId)
    {
        return _customers.FirstOrDefault(
            x => x.CustomerId == customerId);
    }
}
