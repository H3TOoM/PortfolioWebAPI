using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PortfolioWebAPI.Entities
{
    public class Education
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [ForeignKey(nameof(Profile))]
        public int ProfileId { get; set; }

        [Required]
        [MaxLength(200)]
        public string Institution { get; set; } = null!;

        [MaxLength(150)]
        public string? Degree { get; set; }

        [MaxLength(150)]
        public string? Field { get; set; }

        public int? GraduationYear { get; set; }

        // Navigation Properties
        [ForeignKey(nameof(ProfileId))]
        public Profile Profile { get; set; } = null!;
    }
}
