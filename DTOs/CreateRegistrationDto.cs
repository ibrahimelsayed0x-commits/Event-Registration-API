using System.ComponentModel.DataAnnotations;

namespace EventRegistration.API.DTOs
{
    public class CreateRegistrationDto
    {
        [Required]
        public int EventId { get; set; }
        [Required]
        public int ParticipantId { get; set; }
    }
}
