using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HotelsManager
{
    public class NotificationManager
    {
        private List<INotification> _notifications = new List<INotification>();

        public void AddNotification(INotification notification)
        {
            _notifications.Add(notification);
        }

        public void Broadcast(string message, string recipient)
        {
            foreach (var notification in _notifications)
            {
                notification.Send(message, recipient);
            }
        }
    }
}
