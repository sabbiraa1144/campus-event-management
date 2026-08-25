using System;
using System.ComponentModel.DataAnnotations;

namespace event_management_system.Models
{
    public class Reservation
    {
        public int Id { get; set; }

        [Required]
        public int EventId { get; set; }

        [Required]
        public int ResourceId { get; set; }

        [Required]
        public DateTime ReservationDate { get; set; }

        [Required]
        public DateTime StartTime { get; set; }

        [Required]
        public DateTime EndTime { get; set; }

        public bool IsConfirmed { get; set; } = false;
    }
}