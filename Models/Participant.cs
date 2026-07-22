using System.ComponentModel.DataAnnotations;
namespace EventRegistration.API.Models
{
    public class Participant
    {
        public int Id { get; set; }

        [Required]
        [MaxLength(100)]
        public string Name { get; set; } = string.Empty;

        [Required]
        [EmailAddress]
        public string Email { get; set; } = string.Empty;

        public ICollection<Registration>? Registrations { get; set; } = new List<Registration>();
    }
}
