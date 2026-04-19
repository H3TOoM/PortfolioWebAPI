using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PortfolioWebAPI.Entities
{
    public class Message
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [ForeignKey(nameof(Profile))]
        public int ProfileId { get; set; }

        [Required]
        [MaxLength(150)]
        public string SenderName { get; set; } = null!;

        [Required]
        [MaxLength(255)]
        public string SenderEmail { get; set; } = null!;

        [MaxLength(200)]
        public string? Subject { get; set; }

        [MaxLength(int.MaxValue)]
        public string? Body { get; set; }

        public DateTime SentAt { get; set; } = DateTime.UtcNow;

        public bool IsRead { get; set; } = false;

        // Navigation Properties
        [ForeignKey(nameof(ProfileId))]
        public Profile Profile { get; set; } = null!;
    }
}
