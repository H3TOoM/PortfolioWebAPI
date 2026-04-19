namespace PortfolioWebAPI.DTOs.Skill
{
    public class SkillResponseDto
    {
        public int Id { get; set; }
        public int ProfileId { get; set; }
        public string Name { get; set; } = null!;
        public string? Category { get; set; }
        public string? Proficiency { get; set; }
    }
}
