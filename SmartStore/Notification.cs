namespace SmartStore;

using System.Runtime.CompilerServices;

public interface INotifier
{
    public void SendNotification(string message);
}

public class EmailNotifier : INotifier {

    public void SendNotification (string message)
{
        Console.WriteLine("--------Email Notificaiton---------");
        Console.WriteLine($"Unread E-mail Message: {message}");
        Console.WriteLine("------End Of Email------");

    }
}

public class SmsNotifier : INotifier
{
    public void SendNotification (string message)
{
        Console.WriteLine("--------SMS Notificaiton---------");
        Console.WriteLine($"Unread SMS Message: {message}");
        Console.WriteLine("--------End Of Message--------");

    }
}

