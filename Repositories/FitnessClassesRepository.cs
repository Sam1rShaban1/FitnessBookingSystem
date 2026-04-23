using FitnessBookingSystem.Data;
using FitnessBookingSystem.Models;
using Microsoft.EntityFrameworkCore;

namespace FitnessBookingSystem.Repositories
{
    public class FitnessClassesRepository : IFitnessClassesRepository
    {
        private readonly FitnessBookingDbContext _context;

        public FitnessClassesRepository(FitnessBookingDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<FitnessClass>> GetUpcomingClassesAsync()
        {
            return await _context.FitnessClasses
                .Include(fc => fc.Bookings)
                .ToListAsync();
        }

        public async Task<FitnessClass> CreateFitnessClassAsync(FitnessClass fitnessClass)
        {
            _context.FitnessClasses.Add(fitnessClass);
            await _context.SaveChangesAsync();
            return fitnessClass;
        }

        public async Task<IEnumerable<Booking>> GetBookingsByClassIdAsync(int classId)
        {
            return await _context.Bookings
                .Where(b => b.FitnessClassId == classId)
                .ToListAsync();
        }
    }
}
