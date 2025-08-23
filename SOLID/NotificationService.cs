namespace Practica_Principios.SOLID;

public class NotificationService
{
    public void SendEmail(string email, string message)
    {
        Console.WriteLine($"Sending Email to: {email}: {message}");
    }

    public void SendSms(string phoneNumber, string message)
    {
        Console.WriteLine($"Sending Sms to: {phoneNumber}: {message}");
    }
}