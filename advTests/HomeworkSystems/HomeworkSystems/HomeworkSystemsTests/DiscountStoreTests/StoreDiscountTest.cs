namespace HomeworkSystemsTests;

using Xunit;
using HomeworkSystems;

public class StoreDiscountTest
{
    [Fact]
    public void CalculateDiscount_WhenCustomerTypeNew_ReturnsFivePercentDiscount()
    {
        //Assert
        FakeCustomerRepository fakeCustomerRepository = new FakeCustomerRepository();
        DiscountCalculator discountCalculator = new DiscountCalculator(fakeCustomerRepository);
        
        //Act
        double result = discountCalculator.CalculateDiscount(1, 30);
        
        //Assert
        double expected = 1.5;
        Assert.Equal(expected, result);
    }
    
    [Fact]
    public void CalculateDiscount_WhenCustomerTypeRegular_ReturnsTenPercentDiscount()
    {
        //Assert
        FakeCustomerRepository fakeCustomerRepository = new FakeCustomerRepository();
        DiscountCalculator discountCalculator = new DiscountCalculator(fakeCustomerRepository);
        
        //Act
        double result = discountCalculator.CalculateDiscount(2, 50);
        
        //Assert
        double expected = 5;
        Assert.Equal(expected, result);
    }
    
    [Fact]
    public void CalculateDiscount_WhenCustomerTypeVIP_ReturnsTwentyPercentDiscount()
    {
        //Assert
        FakeCustomerRepository fakeCustomerRepository = new FakeCustomerRepository();
        DiscountCalculator discountCalculator = new DiscountCalculator(fakeCustomerRepository);
        
        //Act
        double result = discountCalculator.CalculateDiscount(3, 100);
        
        //Assert
        double expected = 20;
        Assert.Equal(expected, result);
    }
}