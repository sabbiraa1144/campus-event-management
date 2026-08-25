using System;
using System.Collections.Generic;
using System.Linq;
using event_management_system.Models;

namespace event_management_system.Services
{
    public class ResourceService
    {
        private readonly ApplicationData _data;

        public ResourceService(ApplicationData data)
        {
            _data = data;
        }

        public void AddResource(Resource resource)
        {
            if (resource == null)
            {
                throw new ArgumentNullException(nameof(resource));
            }

            if (string.IsNullOrWhiteSpace(resource.Name))
            {
                throw new ArgumentException(
                    "Resource name is required."
                );
            }

            _data.Resources.Add(resource);
        }

        public List<Resource> GetAvailableResources()
        {
            return _data.Resources
                .Where(r => r.IsAvailable)
                .OrderBy(r => r.Name)
                .ToList();
        }

        public bool IsResourceAvailable(
            int resourceId,
            DateTime reservationDate,
            DateTime startTime,
            DateTime endTime)
        {
            return !_data.Reservations.Any(r =>
                r.ResourceId == resourceId &&
                r.ReservationDate.Date == reservationDate.Date &&
                startTime < r.EndTime &&
                endTime > r.StartTime &&
                r.IsConfirmed);
        }

        public void ReserveResource(Reservation reservation)
        {
            if (reservation == null)
            {
                throw new ArgumentNullException(nameof(reservation));
            }

            if (reservation.EndTime <= reservation.StartTime)
            {
                throw new ArgumentException(
                    "End time must be after start time."
                );
            }

            bool available = IsResourceAvailable(
                reservation.ResourceId,
                reservation.ReservationDate,
                reservation.StartTime,
                reservation.EndTime
            );

            if (!available)
            {
                throw new InvalidOperationException(
                    "The requested resource is already reserved."
                );
            }

            reservation.IsConfirmed = true;
            _data.Reservations.Add(reservation);
        }
    }
}