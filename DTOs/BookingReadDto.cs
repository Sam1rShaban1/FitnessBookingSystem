namespace FitnessBookingSystem.DTOs
{
    public class BookingReadDto
    {
        public int Id { get; set; }
        public string MemberName { get; set; } = string.Empty;
        public string MemberEmail { get; set; } = string.Empty;
        public DateTime BookingDate { get; set; }
    }
}
