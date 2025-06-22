namespace SRP_Workshop;

public class EmailSender
{
    public void SendEmail(Email email)
    {
        Console.WriteLine($"Sending email from {email.Sender} to {email.Recipient}: {email.Subject}, {email.Body} ");
    }
}