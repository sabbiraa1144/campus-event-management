using System;
using System.Collections.Generic;
using System.Linq;
using event_management_system.Models;

namespace event_management_system.Services
{
    public class ReservationService
    {
        private readonly ApplicationData _data;
        private readonly EventNotifier _notifier;

        public ReservationService(
            ApplicationData data,
            EventNotifier notifier)
        {
            _data = data;
            _notifier = notifier;
        }

        public void CreateReservation(Reservation reservation)
        {
            if (reservation == null)
            {
                throw new ArgumentNullException(nameof(reservation));
            }

            if (reservation.EndTime <= reservation.StartTime)
            {
                throw new ArgumentException(
                    "End time must be after start time.");
            }

            bool conflictExists = _data.Reservations.Any(r =>
                r.ResourceId == reservation.ResourceId &&
                r.ReservationDate.Date == reservation.ReservationDate.Date &&
                r.IsConfirmed &&
                reservation.StartTime < r.EndTime &&
                reservation.EndTime > r.StartTime);

            if (conflictExists)
            {
                _notifier.SendNotification(
                    "Resource conflict: the requested resource is already reserved.");

                throw new InvalidOperationException(
                    "The requested resource is already reserved for this time.");
            }

            reservation.IsConfirmed = true;

            _data.Reservations.Add(reservation);
        }

        public List<Reservation> GetReservationsForEvent(int eventId)
        {
            return _data.Reservations
                .Where(r => r.EventId == eventId)
                .OrderBy(r => r.ReservationDate)
                .ThenBy(r => r.StartTime)
                .ToList();
        }

        public List<Reservation> GetReservationsForResource(int resourceId)
        {
            return _data.Reservations
                .Where(r => r.ResourceId == resourceId)
                .OrderBy(r => r.ReservationDate)
                .ThenBy(r => r.StartTime)
                .ToList();
        }
    }
}