using System.Collections.Generic;

namespace event_management_system.Models
{
    public class ApplicationData
    {
        public List<User> Users { get; set; } = new List<User>();

        public List<Event> Events { get; set; } = new List<Event>();

        public List<Resource> Resources { get; set; } = new List<Resource>();

        public List<Reservation> Reservations { get; set; } = new List<Reservation>();

        public List<Registration> Registrations { get; set; } = new List<Registration>();

        public List<Notification> Notifications { get; set; } = new List<Notification>();
    }
}