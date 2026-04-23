using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace FitnessBookingSystem.Models
{
    public class Booking
    {
        [Key]
        public int Id { get; set; }

        [ForeignKey("FitnessClass")]
        public int FitnessClassId { get; set; }

        [Required]
        [MaxLength(100)]
        public string MemberName { get; set; } = string.Empty;

        [Required]
        [EmailAddress]
        [MaxLength(100)]
        public string MemberEmail { get; set; } = string.Empty;

        [Required]
        public DateTime BookingDate { get; set; }

        public FitnessClass FitnessClass { get; set; } = null!;
    }
}
