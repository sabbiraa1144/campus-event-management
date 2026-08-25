using System;
using System.ComponentModel.DataAnnotations;

namespace event_management_system.Models
{
    public class Registration
    {
        public int Id { get; set; }

        [Required]
        public int UserId { get; set; }

        [Required]
        public int EventId { get; set; }

        public DateTime RegistrationDate { get; set; } = DateTime.Now;

        public bool IsConfirmed { get; set; } = false;

        public string Status { get; set; } = "Pending";
    }
}