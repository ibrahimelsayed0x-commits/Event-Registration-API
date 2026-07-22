using System.ComponentModel.DataAnnotations;
namespace EventRegistration.API.Models
{
    public class Registration
    {
        public int Id { get; set; }
        [Required]
        public int EventId { get; set; }
        [Required]
        public int ParticipantId { get; set; }
        [Required]

        public Event? Event { get; set; }
        public Participant? Participant { get; set; }
    }
}
