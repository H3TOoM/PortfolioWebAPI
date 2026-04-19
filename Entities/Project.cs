using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PortfolioWebAPI.Entities
{
    public class Project
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [ForeignKey(nameof(Profile))]
        public int ProfileId { get; set; }

        [Required]
        [MaxLength(200)]
        public string Title { get; set; } = null!;

        [MaxLength(int.MaxValue)]
        public string? Description { get; set; }

        [MaxLength(500)]
        public string? ImageUrl { get; set; }

        [MaxLength(500)]
        public string? LiveDemoUrl { get; set; }

        [MaxLength(500)]
        public string? RepoUrl { get; set; }

        public bool Featured { get; set; } = false;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        // Navigation Properties
        [ForeignKey(nameof(ProfileId))]
        public Profile Profile { get; set; } = null!;
    }
}
