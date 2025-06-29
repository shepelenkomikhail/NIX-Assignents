using HomeworkSystems;

namespace HomeworkSystemsTests;

public class FakeCustomerRepository : ICustomerRepository
{
    public List<Customer> _customers;

    public FakeCustomerRepository()
    {
        _customers = new List<Customer>();
        _customers.Add(new Customer() { Id = 1, Name = "John Doe", Type = CustomerType.New, RegistrationDate = DateTime.Now});
        _customers.Add(new Customer() { Id = 2, Name = "James", Type = CustomerType.Regular, RegistrationDate = DateTime.Now });
        _customers.Add(new Customer() { Id = 3, Name = "Alex", Type = CustomerType.VIP, RegistrationDate = DateTime.Now });
    }

    public Customer GetCustomer(int customerId)
    {
        Customer foundCustomer = _customers.Find(customer => customer.Id == customerId);
        if (foundCustomer == null) 
            throw new Exception("Customer not found");
        return foundCustomer;
    }
}