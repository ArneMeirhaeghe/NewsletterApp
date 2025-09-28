using System.ComponentModel.DataAnnotations;

namespace NewsletterApp.Models
{
    // Represents a newsletter subscriber
    public class Subscriber
    {
        public int Id { get; set; }

        [Required]
        [EmailAddress]
        [MaxLength(320)] // RFC standard max length
        public string Email { get; set; } = null!;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}
