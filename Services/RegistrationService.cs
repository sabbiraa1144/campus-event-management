using System;
using System.Collections.Generic;
using System.Linq;
using event_management_system.Models;

namespace event_management_system.Services
{
    public class RegistrationService
    {
        private readonly ApplicationData _data;
        private readonly EventNotifier _notifier;

        public RegistrationService(
            ApplicationData data,
            EventNotifier notifier)
        {
            _data = data;
            _notifier = notifier;
        }

        public void RegisterParticipant(Registration registration)
        {
            if (registration == null)
            {
                throw new ArgumentNullException(nameof(registration));
            }

            Event? selectedEvent = _data.Events
                .FirstOrDefault(e => e.Id == registration.EventId);

            if (selectedEvent == null)
            {
                throw new KeyNotFoundException(
                    "Event not found.");
            }

            if (selectedEvent.IsCancelled)
            {
                throw new InvalidOperationException(
                    "Registration is not available for a cancelled event.");
            }

            int registeredCount = _data.Registrations
                .Count(r =>
                    r.EventId == registration.EventId &&
                    r.IsConfirmed);

            if (registeredCount >= selectedEvent.Capacity)
            {
                _notifier.SendNotification(
                    "Event capacity has been reached.");

                throw new InvalidOperationException(
                    "No seats are available for this event.");
            }

            bool alreadyRegistered = _data.Registrations
                .Any(r =>
                    r.EventId == registration.EventId &&
                    r.UserId == registration.UserId);

            if (alreadyRegistered)
            {
                throw new InvalidOperationException(
                    "Participant is already registered for this event.");
            }

            registration.RegistrationDate = DateTime.Now;
            registration.IsConfirmed = true;
            registration.Status = "Confirmed";

            _data.Registrations.Add(registration);

            _notifier.SendNotification(
                "Participant registration completed successfully.");
        }

        public int GetRemainingSeats(int eventId)
        {
            Event? selectedEvent = _data.Events
                .FirstOrDefault(e => e.Id == eventId);

            if (selectedEvent == null)
            {
                throw new KeyNotFoundException(
                    "Event not found.");
            }

            int registeredCount = _data.Registrations
                .Count(r =>
                    r.EventId == eventId &&
                    r.IsConfirmed);

            return Math.Max(
                0,
                selectedEvent.Capacity - registeredCount);
        }

        public List<Registration> GetEventRegistrations(
            int eventId)
        {
            return _data.Registrations
                .Where(r =>
                    r.EventId == eventId &&
                    r.IsConfirmed)
                .OrderBy(r => r.RegistrationDate)
                .ToList();
        }
    }
}