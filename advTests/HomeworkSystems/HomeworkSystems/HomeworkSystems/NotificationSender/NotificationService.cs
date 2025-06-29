namespace HomeworkSystems;

public class NotificationService
{
    private IEmailSender _emailSender;
    
    public NotificationService(IEmailSender emailSender)
    {
        _emailSender = emailSender;
    }

    public void SendEmail(string email, string subject, string message)
    {
        Console.WriteLine($"SENT EMAIL - email: {email}, subject: {subject}, message: {message}");
    }

    public void SendSms(string phone, string message)
    {
        Console.WriteLine($"SENT SMS - phone: {phone}, message: {message}");
    }

    public void SendOrderConfirmation(string customerEmail, int orderId)
    {
        _emailSender.SendEmail(customerEmail, "Order confirmation", $"Order #{orderId}");
    }
}