using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PortfolioWebAPI.Entities
{
    public class Experience
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [ForeignKey(nameof(Profile))]
        public int ProfileId { get; set; }

        [Required]
        [MaxLength(200)]
        public string Company { get; set; } = null!;

        [Required]
        [MaxLength(150)]
        public string Role { get; set; } = null!;

        [MaxLength(int.MaxValue)]
        public string? Description { get; set; }

        public DateTime StartDate { get; set; }

        public DateTime? EndDate { get; set; }

        public bool IsCurrent { get; set; } = false;

        // Navigation Properties
        [ForeignKey(nameof(ProfileId))]
        public Profile Profile { get; set; } = null!;
    }
}
