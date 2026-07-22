using System.ComponentModel.DataAnnotations;

namespace EventRegistration.API.DTOs
{
    public class CreateParticipantDto
    {
        [Required]
        public string Name { get; set; } = string.Empty;
        [Required]
        [EmailAddress]
        public string Email { get; set; } = string.Empty;
    }
}
