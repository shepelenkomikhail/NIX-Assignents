using ConsoleApp1;

namespace ConsoleApp1Tests;

using Xunit;

public class Class1
{
    [Fact]
    public void StrongPassword_WhenIsStrongCalled_ShouldReturnTrue()
    {
        var validator = new PasswordValidator();
        Assert.True(validator.IsStrong("Password1"));
    }

    [Fact]
    public void PasswordWithoutDigits_WhenIsStrongCalled_ShouldReturnFalse()
    {
        var validator = new PasswordValidator();
        Assert.False(validator.IsStrong("Password"));
    }

    [Fact]
    public void PasswordWithoutUppercase_WhenIsStrongCalled_ShouldReturnFalse()
    {
        var validator = new PasswordValidator();
        Assert.False(validator.IsStrong("password1"));
    }

    [Fact]
    public void PasswordTooShort_WhenIsStrongCalled_ShouldReturnFalse()
    {
        var validator = new PasswordValidator();
        Assert.False(validator.IsStrong("Pas1"));
    }

    [Theory]
    [InlineData("")]
    [InlineData(null)]
    [InlineData("     ")]
    public void NullOrEmptyPassword_WhenIsStrongCalled_ShouldReturnFalse(string input)
    {
        var validator = new PasswordValidator();
        Assert.False(validator.IsStrong(input));
    }

    [Fact]
    public void ConvertZeroHours_WhenHoursToMinutesCalled_ShouldReturnZero()
    {
        var converter = new TimeConverter();
        Assert.Equal(0, converter.HoursToMinutes(0));
    }

    [Fact]
    public void ConvertPositiveHours_WhenHoursToMinutesCalled_ShouldReturnExpectedMinutes()
    {
        var converter = new TimeConverter();
        Assert.Equal(180, converter.HoursToMinutes(3));
    }

    [Fact]
    public void NegativeHours_WhenHoursToMinutesCalled_ShouldThrowException()
    {
        var converter = new TimeConverter();
        Assert.Throws<ArgumentException>(() => converter.HoursToMinutes(-1));
    }
    
    [Fact]
    public void AgeLessThan13_WhenHoursToMinutesCalled_ShouldReturnFalse()
    {
        var checker = new AgeChecker();
        Assert.False(checker.CanRegister(12));
    }

    [Fact]
    public void AgeEqualTo13_WhenHoursToMinutesCalled_ShouldReturnTrue()
    {
        var checker = new AgeChecker();
        Assert.True(checker.CanRegister(13));
    }

    [Fact]
    public void AgeGreaterThan13_WhenHoursToMinutesCalled_ShouldReturnTrue()
    {
        var checker = new AgeChecker();
        Assert.True(checker.CanRegister(18));
    }
}