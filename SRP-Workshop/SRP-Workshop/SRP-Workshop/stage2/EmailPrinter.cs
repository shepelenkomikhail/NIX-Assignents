namespace SRP_Workshop;

public class EmailPrinter
{
    public void PrintEmail(string subject, string body)
    {
        Console.WriteLine($"Email's subject: {subject}, body: {body}");
    }
}