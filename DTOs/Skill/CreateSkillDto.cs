namespace PortfolioWebAPI.DTOs.Skill
{
    public class CreateSkillDto
    {
        public int ProfileId { get; set; }
        public string Name { get; set; } = null!;
        public string? Category { get; set; }
        public string? Proficiency { get; set; }
    }
}
