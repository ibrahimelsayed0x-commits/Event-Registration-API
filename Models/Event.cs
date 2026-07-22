using System.ComponentModel.DataAnnotations;
using System.Data;
namespace EventRegistration.API.Models
{
    public class Event
    {
        public int Id { get; set; }

        [Required]
        [MaxLength(100)]
        public string Title { get; set; } = string.Empty;

        [Required]
        public DateTime Date { get; set; }

        [Required]
        [MaxLength(100)]
        public string Location { get; set; } = string.Empty;

        public ICollection<Registration>? Registrations { get; set; } = new List<Registration>();

    }
}
