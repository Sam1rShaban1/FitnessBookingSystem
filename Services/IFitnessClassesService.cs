using FitnessBookingSystem.DTOs;

namespace FitnessBookingSystem.Services
{
    public interface IFitnessClassesService
    {
        Task<IEnumerable<FitnessClassReadDto>> GetUpcomingClassesAsync();
        Task<FitnessClassReadDto?> CreateFitnessClassAsync(FitnessClassCreateDto dto);
        Task<IEnumerable<BookingReadDto>?> GetBookingsByClassIdAsync(int classId);
    }
}
