namespace finalboss;

using System.Net.Mail;

public class SMSNotifications : INotifications
{
    private string? Recipient { get; set; }
    private string? MobileNumber { get; set; }
    private string? Message { get; set; }

    public void SendNotification(string recipient, string message)
    {
        //TODO
    }
}

public class EmailNotifications : INotifications
{
    private string? Recipient { get; set; }
    private string? Email { get; set; }

    public void SendNotification(string recipient, string message)
    {
        //TODO
    }
}