using System;

namespace event_management_system.Services
{
    public delegate void EventNotificationHandler(string message);

    public interface IEventNotifier
    {
        event EventNotificationHandler? NotificationTriggered;

        void SendNotification(string message);
    }
}