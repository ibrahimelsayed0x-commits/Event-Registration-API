using Microsoft.AspNetCore.Mvc;
using EventRegistration.API.Data;
using EventRegistration.API.Models;
using EventRegistration.API.DTOs;
using Microsoft.EntityFrameworkCore;
namespace EventRegistration.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class RegistrationController : ControllerBase
    {
        private readonly AppDbContext _context;
        public RegistrationController(AppDbContext context)
        {
            _context = context;
        }
        [HttpPost]
        public async Task<IActionResult> Create(CreateRegistrationDto dto)
        {
            var eventItem = await _context.Events.FindAsync(dto.EventId);
            if (eventItem == null)
            {
                return NotFound($"Event with ID {dto.EventId} not found.");
            }
            var participant = await _context.Participants.FindAsync(dto.ParticipantId);
            if (participant == null)
            {
                return NotFound($"Participant with ID {dto.ParticipantId} not found.");
            }
            var exitingRegistration = await _context.Registrations
                .FirstOrDefaultAsync(r => r.EventId == dto.EventId && r.ParticipantId == dto.ParticipantId);
            if (exitingRegistration != null)
            {
                return BadRequest("Participant is already registered for this event.");
            }
            var registration = new Registration
            {
                EventId = dto.EventId,
                ParticipantId = dto.ParticipantId
            };
            _context.Registrations.Add(registration);
            await _context.SaveChangesAsync();
            return CreatedAtAction(nameof(Create), new { id = registration.Id }, registration);
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var registrations = await _context.Registrations
                .Include(r => r.Event)
                .Include(r => r.Participant)
                .ToListAsync();
            return Ok(registrations);
        }

    }
}
