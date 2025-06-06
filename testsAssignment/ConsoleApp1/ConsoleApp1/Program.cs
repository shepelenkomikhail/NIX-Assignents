namespace ConsoleApp1;

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("Hello, World!");
    }
}

public class PasswordValidator
{
    public bool IsStrong(string password)
    {
        if (string.IsNullOrWhiteSpace(password)) return false;
        if (password.Length < 8) return false;
        if (!password.Any(char.IsDigit)) return false;
        if (!password.Any(char.IsUpper)) return false;

        return true;
    }
}

public class TimeConverter
{
    public int HoursToMinutes(int hours)
    {
        if (hours < 0)
            throw new ArgumentException("Hours cannot be negative.");

        return hours * 60;
    }
}

public class AgeChecker
{
    public bool CanRegister(int age)
    {
        return age >= 13;
    }
}

