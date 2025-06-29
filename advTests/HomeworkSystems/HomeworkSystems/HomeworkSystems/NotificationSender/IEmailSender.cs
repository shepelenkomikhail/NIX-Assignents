namespace HomeworkSystems;

public interface IEmailSender
{
    void SendEmail(string email, string subject, string message);
    void SendSms(string phone, string message);
}