using System;
using System.ComponentModel.DataAnnotations;

namespace event_management_system.Models
{
    public enum EventCategory
    {
        Seminar,
        Workshop,
        Competition,
        CulturalProgram,
        SportsEvent
    }

    public class Event
    {
        public int Id { get; set; }

        [Required]
        [StringLength(150)]
        public string Title { get; set; } = string.Empty;

        [Required]
        [StringLength(500)]
        public string Description { get; set; } = string.Empty;

        [Required]
        public EventCategory Category { get; set; }

        [Required]
        public DateTime EventDate { get; set; }

        [Required]
        public DateTime StartTime { get; set; }

        [Required]
        public DateTime EndTime { get; set; }

        [Range(1, 10000)]
        public int Capacity { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.Now;

        public DateTime UpdatedAt { get; set; } = DateTime.Now;

        public bool IsCancelled { get; set; } = false;
    }
}