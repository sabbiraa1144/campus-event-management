using System.ComponentModel.DataAnnotations;

namespace event_management_system.Models
{
    public enum ResourceType
    {
        Classroom,
        Laboratory,
        Auditorium,
        Projector,
        Equipment
    }

    public class Resource
    {
        public int Id { get; set; }

        [Required]
        [StringLength(100)]
        public string Name { get; set; } = string.Empty;

        [Required]
        public ResourceType Type { get; set; }

        [Range(1, 10000)]
        public int Capacity { get; set; }

        public bool IsAvailable { get; set; } = true;
    }
}