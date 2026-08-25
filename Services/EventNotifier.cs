using System;

namespace event_management_system.Services
{
    public class EventNotifier : IEventNotifier
    {
        public event EventNotificationHandler? NotificationTriggered;

        public void SendNotification(string message)
        {
            NotificationTriggered?.Invoke(message);
        }
    }
}