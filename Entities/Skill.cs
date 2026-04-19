using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PortfolioWebAPI.Entities
{
    public class Skill
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [ForeignKey(nameof(Profile))]
        public int ProfileId { get; set; }

        [Required]
        [MaxLength(100)]
        public string Name { get; set; } = null!;

        [MaxLength(100)]
        public string? Category { get; set; }

        public ProficiencyLevel? Proficiency { get; set; }

        // Navigation Properties
        [ForeignKey(nameof(ProfileId))]
        public Profile Profile { get; set; } = null!;
    }
}
