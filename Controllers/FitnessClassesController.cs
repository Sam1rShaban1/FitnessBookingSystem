using Microsoft.AspNetCore.Mvc;
using FitnessBookingSystem.DTOs;
using FitnessBookingSystem.Services;

namespace FitnessBookingSystem.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class FitnessClassesController : ControllerBase
    {
        private readonly IFitnessClassesService _service;

        public FitnessClassesController(IFitnessClassesService service)
        {
            _service = service;
        }

        [HttpGet("upcoming")]
        public async Task<ActionResult<IEnumerable<FitnessClassReadDto>>> GetUpcomingClasses()
        {
            var classes = await _service.GetUpcomingClassesAsync();
            return Ok(classes);
        }

        [HttpPost]
        public async Task<ActionResult<FitnessClassReadDto>> CreateFitnessClass([FromBody] FitnessClassCreateDto dto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var createdClass = await _service.CreateFitnessClassAsync(dto);

            if (createdClass == null)
            {
                return BadRequest("ScheduledDate must be in the future and Capacity must be greater than zero.");
            }

            return CreatedAtAction(nameof(GetUpcomingClasses), new { id = createdClass.Id }, createdClass);
        }

        [HttpGet("{id}/bookings")]
        public async Task<ActionResult<IEnumerable<BookingReadDto>>> GetBookingsByClassId(int id)
        {
            var bookings = await _service.GetBookingsByClassIdAsync(id);

            if (bookings == null)
            {
                return NotFound();
            }

            return Ok(bookings);
        }
    }
}
