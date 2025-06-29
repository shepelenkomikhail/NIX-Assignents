namespace HomeworkSystems;

public class DiscountCalculator
{
    private readonly ICustomerRepository _customerRepository;

    public DiscountCalculator(ICustomerRepository customerRepository)
    {
        _customerRepository = customerRepository;
    }
    
    public double CalculateDiscount(int customerId, decimal orderAmount)
    {
        Customer customer = _customerRepository.GetCustomer(customerId);
        
        switch (customer.Type)
        {
            case CustomerType.New:
                return (double)(orderAmount * 0.05m);
            case CustomerType.Regular:
                return (double)(orderAmount * 0.10m);
            case CustomerType.VIP:
                return (double)(orderAmount * 0.20m);
            default:
                throw new ArgumentOutOfRangeException();
        }
    }
}