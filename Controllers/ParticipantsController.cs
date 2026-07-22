using Microsoft.AspNetCore.Mvc;
using EventRegistration.API.Data;
using EventRegistration.API.Models;
using EventRegistration.API.DTOs;
using Microsoft.EntityFrameworkCore;
namespace EventRegistration.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ParticipantsController : ControllerBase
    {
        private readonly AppDbContext _context;
        public ParticipantsController(AppDbContext context)
        {
            _context = context;
        }

        [HttpPost]
        public async Task<IActionResult> Create(CreateParticipantDto dto)
        {
            var existingParticipant = await _context.Participants.FirstOrDefaultAsync(p => p.Email == dto.Email);
            if (existingParticipant != null)
            {
                return BadRequest("A participant with the same email already exists.");
            }
            var newParticipant = new Participant
            {
                Name = dto.Name,
                Email = dto.Email
            };
            _context.Participants.Add(newParticipant);
            await _context.SaveChangesAsync();
            return CreatedAtAction(nameof(Create), new { id = newParticipant.Id }, newParticipant);
        }
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var participants = await _context.Participants.ToListAsync();
            return Ok(participants);
        }
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var participant = await _context.Participants.FirstOrDefaultAsync(p => p.Id == id);
            if (participant == null)
            {
                return NotFound("Participant not found.");
            }
            return Ok(participant);
        }
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var participant = await _context.Participants.FirstOrDefaultAsync(p => p.Id == id);
            if (participant == null)
            {
                return NotFound("Participant not found.");
            }
            _context.Participants.Remove(participant);
            await _context.SaveChangesAsync();
            return Ok("Participant deleted.");
        }
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, CreateParticipantDto dto)
        {
            var participant = await _context.Participants.FirstOrDefaultAsync(p => p.Id == id);
            if (participant == null)
            {
                return NotFound("Participant not found.");
            }
            participant.Name = dto.Name;
            participant.Email = dto.Email;
            await _context.SaveChangesAsync();
            return Ok(participant);
        }
    }
}
