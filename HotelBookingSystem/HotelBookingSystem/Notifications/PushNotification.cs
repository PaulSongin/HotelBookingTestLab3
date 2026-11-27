using System;

namespace HotelsManager
{
    public class PushNotification : INotification
    {
        public NotificationType Type => NotificationType.Push;

        public bool Send(string message, string recipient)
        {
            Console.WriteLine($" Push-уведомление для {recipient}: {message}");
            return true;
        }
    }
}
