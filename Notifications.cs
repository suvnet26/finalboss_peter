using System.Net.Mail;

public class SMSNotifications : INotifications
{
    private string Recipient { get; set; }
    private string MobileNumber { get; set; }
    private string Message { get; set; }

    void SendNotification(string recipient, string message)


}

public class EmailNotifications : INotifications
{

}