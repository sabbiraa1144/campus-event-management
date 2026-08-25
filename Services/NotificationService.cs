using System;
using System.Collections.Generic;
using System.Linq;
using event_management_system.Models;

namespace event_management_system.Services
{
    public class NotificationService
    {
        private readonly ApplicationData _data;

        public NotificationService(ApplicationData data)
        {
            _data = data;
        }

        public void AddNotification(
            int userId,
            string message,
            NotificationType type)
        {
            if (string.IsNullOrWhiteSpace(message))
            {
                throw new ArgumentException(
                    "Notification message is required.");
            }

            Notification notification = new Notification
            {
                Id = _data.Notifications.Count + 1,
                UserId = userId,
                Message = message,
                Type = type.ToString(),
                CreatedAt = DateTime.Now,
                IsRead = false
            };

            _data.Notifications.Add(notification);
        }

        public List<Notification> GetUserNotifications(int userId)
        {
            return _data.Notifications
                .Where(n => n.UserId == userId)
                .OrderByDescending(n => n.CreatedAt)
                .ToList();
        }

        public void MarkAsRead(int notificationId)
        {
            Notification? notification = _data.Notifications
                .FirstOrDefault(n => n.Id == notificationId);

            if (notification == null)
            {
                throw new KeyNotFoundException(
                    "Notification not found.");
            }

            notification.IsRead = true;
        }
    }
}