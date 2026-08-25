using System;
using System.Collections.Generic;
using System.Linq;
using event_management_system.Models;

namespace event_management_system.Services
{
    public class EventService
    {
        private readonly ApplicationData _data;

        public EventService(ApplicationData data)
        {
            _data = data;
        }

        public void AddEvent(Event newEvent)
        {
            if (newEvent == null)
            {
                throw new ArgumentNullException(nameof(newEvent));
            }

            newEvent.Id = _data.Events.Count == 0
                ? 1
                : _data.Events.Max(e => e.Id) + 1;

            newEvent.CreatedAt = DateTime.Now;
            newEvent.UpdatedAt = DateTime.Now;
            newEvent.IsCancelled = false;

            _data.Events.Add(newEvent);
        }

        public void UpdateEvent(Event updatedEvent)
        {
            if (updatedEvent == null)
            {
                throw new ArgumentNullException(nameof(updatedEvent));
            }

            Event? existingEvent = _data.Events
                .FirstOrDefault(e => e.Id == updatedEvent.Id);

            if (existingEvent == null)
            {
                throw new KeyNotFoundException(
                    "Event not found.");
            }

            existingEvent.Title = updatedEvent.Title;
            existingEvent.Description = updatedEvent.Description;
            existingEvent.Category = updatedEvent.Category;
            existingEvent.EventDate = updatedEvent.EventDate;
            existingEvent.StartTime = updatedEvent.StartTime;
            existingEvent.EndTime = updatedEvent.EndTime;
            existingEvent.Capacity = updatedEvent.Capacity;
            existingEvent.UpdatedAt = DateTime.Now;
        }

        public void CancelEvent(int eventId)
        {
            Event? selectedEvent = _data.Events
                .FirstOrDefault(e => e.Id == eventId);

            if (selectedEvent == null)
            {
                throw new KeyNotFoundException(
                    "Event not found.");
            }

            selectedEvent.IsCancelled = true;
            selectedEvent.UpdatedAt = DateTime.Now;
        }

        public List<Event> GetAllEvents()
        {
            return _data.Events
                .OrderBy(e => e.EventDate)
                .ThenBy(e => e.StartTime)
                .ToList();
        }

        public Event? GetEventById(int eventId)
        {
            return _data.Events
                .FirstOrDefault(e => e.Id == eventId);
        }

        public List<Event> GetUpcomingEvents()
        {
            return _data.Events
                .Where(e =>
                    !e.IsCancelled &&
                    e.EventDate.Date >= DateTime.Today)
                .OrderBy(e => e.EventDate)
                .ThenBy(e => e.StartTime)
                .ToList();
        }
    }
}