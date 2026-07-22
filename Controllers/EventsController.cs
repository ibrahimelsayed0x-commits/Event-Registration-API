using Microsoft.AspNetCore.Mvc;
using EventRegistration.API.Data;
using EventRegistration.API.Models;
using EventRegistration.API.DTOs;
using Microsoft.EntityFrameworkCore;
namespace EventRegistration.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class EventsController : ControllerBase  
    {
        private readonly AppDbContext _context;
        public EventsController(AppDbContext context)
        {
            _context = context;
        }

        [HttpPost]
        public async Task<IActionResult> Create(CreateEventDto dto)
        {
            var existingEvent = await _context.Events.FirstOrDefaultAsync(e => e.Title == dto.Title && e.Date == dto.Date);
            if (existingEvent != null)
            {
                return BadRequest("An event with the same title and date already exists.");
            }
            var newEvent = new Event
            {
                Title = dto.Title,
                Date = dto.Date,
                Location = dto.Location
            };
            _context.Events.Add(newEvent);
            await _context.SaveChangesAsync();
            return CreatedAtAction(nameof(Create), new { id = newEvent.Id }, newEvent);
        }
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var events = await _context.Events.ToListAsync();
            return Ok(events);
        }
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var eventItem = await _context.Events.FindAsync(id);
            if (eventItem == null)
            {
                return NotFound("Event not found.");
            }
            return Ok(eventItem);
        }
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteById(int id)
        {
            var eventItem = await _context.Events.FindAsync(id);
            if (eventItem == null)
            {
                return NotFound("Event not found.");
            }
            _context.Events.Remove(eventItem);
            await _context.SaveChangesAsync();
            return NoContent();
        }
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateById(int id, CreateEventDto dto)
        {
            var eventItem = await _context.Events.FindAsync(id);
            if (eventItem == null)
            {
                return NotFound("Event not found.");
            }
            eventItem.Title = dto.Title;
            eventItem.Date = dto.Date;
            eventItem.Location = dto.Location;
            await _context.SaveChangesAsync();
            return Ok(eventItem);
        }
    }
}
