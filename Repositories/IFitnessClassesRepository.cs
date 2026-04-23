using FitnessBookingSystem.Models;

namespace FitnessBookingSystem.Repositories
{
    public interface IFitnessClassesRepository
    {
        Task<IEnumerable<FitnessClass>> GetUpcomingClassesAsync();
        Task<FitnessClass> CreateFitnessClassAsync(FitnessClass fitnessClass);
        Task<IEnumerable<Booking>> GetBookingsByClassIdAsync(int classId);
    }
}
