namespace HomeworkSystems;

public interface ICustomerRepository
{
    Customer GetCustomer(int customerId);
}