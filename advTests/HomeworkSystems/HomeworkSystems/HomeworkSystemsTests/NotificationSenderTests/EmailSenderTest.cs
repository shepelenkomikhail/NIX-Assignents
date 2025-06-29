using Castle.Core.Smtp;

namespace HomeworkSystemsTests;

using Moq;
using Xunit;
using HomeworkSystems;

public class EmailSenderTest
{
    [Fact]
    public void SendEmail_WhenCorrectParameters_IsCalledOnce()
    {
        //Arrange
        var mockEmailSender = new Mock<IEmailSender>();
        var notificationService =  new NotificationService(mockEmailSender.Object);
        
        mockEmailSender.Setup(m => m.SendEmail(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>()));
        
        //Act
        notificationService.SendOrderConfirmation("test@mail.com", 123);
        
        //Assert
        mockEmailSender.Verify(m => m.SendEmail("test@mail.com", "Order confirmation", $"Order #{123}"), Times.Once);
    }
    
    [Fact]
    public void SendSMS_WhenCorrectParameters_IsNeverCalled()
    {
        //Arrange
        var mockEmailSender = new Mock<IEmailSender>();
        var notificationService =  new NotificationService(mockEmailSender.Object);
        
        mockEmailSender.Setup(m => m.SendEmail(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>()));
        
        //Act
        notificationService.SendOrderConfirmation("test@mail.com", 123);
        
        //Assert
        mockEmailSender.Verify(m => m.SendSms(default(string), default(string)), Times.Never);
    }
}