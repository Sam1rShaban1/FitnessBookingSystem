using AutoMapper;
using FitnessBookingSystem.DTOs;
using FitnessBookingSystem.Models;

namespace FitnessBookingSystem.DTOs
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            // FitnessClassCreateDto to FitnessClass
            CreateMap<FitnessClassCreateDto, FitnessClass>()
                .ForMember(dest => dest.Id, opt => opt.Ignore());

            // FitnessClass to FitnessClassReadDto
            CreateMap<FitnessClass, FitnessClassReadDto>()
                .ForMember(dest => dest.AvailableSpots, opt => opt.MapFrom(src => src.Capacity - src.Bookings.Count));

            // Booking to BookingReadDto
            CreateMap<Booking, BookingReadDto>();
        }
    }
}
