using AutoMapper;
using FitnessBookingSystem.DTOs;
using FitnessBookingSystem.Models;
using FitnessBookingSystem.Repositories;

namespace FitnessBookingSystem.Services
{
    public class FitnessClassesService : IFitnessClassesService
    {
        private readonly IFitnessClassesRepository _repository;
        private readonly IMapper _mapper;

        public FitnessClassesService(IFitnessClassesRepository repository, IMapper mapper)
        {
            _repository = repository;
            _mapper = mapper;
        }

        public async Task<IEnumerable<FitnessClassReadDto>> GetUpcomingClassesAsync()
        {
            var allClasses = await _repository.GetUpcomingClassesAsync();
            var upcomingClasses = allClasses
                .Where(fc => fc.ScheduledDate >= DateTime.UtcNow)
                .OrderBy(fc => fc.ScheduledDate);
            
            return _mapper.Map<IEnumerable<FitnessClassReadDto>>(upcomingClasses);
        }

        public async Task<FitnessClassReadDto?> CreateFitnessClassAsync(FitnessClassCreateDto dto)
        {
            if (dto.ScheduledDate < DateTime.UtcNow)
            {
                return null;
            }

            if (dto.Capacity <= 0)
            {
                return null;
            }

            var fitnessClass = _mapper.Map<FitnessClass>(dto);
            var createdClass = await _repository.CreateFitnessClassAsync(fitnessClass);
            
            return _mapper.Map<FitnessClassReadDto>(createdClass);
        }

        public async Task<IEnumerable<BookingReadDto>?> GetBookingsByClassIdAsync(int classId)
        {
            var bookings = await _repository.GetBookingsByClassIdAsync(classId);
            
            if (!bookings.Any())
            {
                // Check if the class exists
                var allClasses = await _repository.GetUpcomingClassesAsync();
                var classExists = allClasses.Any(fc => fc.Id == classId);
                
                if (!classExists)
                {
                    return null;
                }
            }

            var orderedBookings = bookings.OrderByDescending(b => b.BookingDate);
            return _mapper.Map<IEnumerable<BookingReadDto>>(orderedBookings);
        }
    }
}
