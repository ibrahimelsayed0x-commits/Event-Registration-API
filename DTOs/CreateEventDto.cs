using System.ComponentModel.DataAnnotations;
namespace EventRegistration.API.DTOs
{
    public class CreateEventDto
    {
        [Required]
        [MaxLength(100)]
        public string Title { get; set; } = string.Empty;

        [Required]
        public DateTime Date { get; set; }
        [Required]
        [MaxLength(100)]
        public string Location { get; set; } = string.Empty;
    }
}
