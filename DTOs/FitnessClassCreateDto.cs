using System.ComponentModel.DataAnnotations;

namespace FitnessBookingSystem.DTOs
{
    public class FitnessClassCreateDto
    {
        [Required]
        [MaxLength(100)]
        public string Name { get; set; } = string.Empty;

        [Required]
        [MaxLength(100)]
        public string Instructor { get; set; } = string.Empty;

        [Required]
        [MaxLength(50)]
        public string Category { get; set; } = string.Empty;

        [Required]
        public DateTime ScheduledDate { get; set; }

        [Range(15, 180)]
        public int DurationMinutes { get; set; }

        [Range(1, 100)]
        public int Capacity { get; set; }
    }
}
