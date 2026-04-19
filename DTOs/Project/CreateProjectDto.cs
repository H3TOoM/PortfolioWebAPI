namespace PortfolioWebAPI.DTOs.Project
{
    public class CreateProjectDto
    {
        public int ProfileId { get; set; }
        public string Title { get; set; } = null!;
        public string? Description { get; set; }
        public string? ImageUrl { get; set; }
        public string? LiveDemoUrl { get; set; }
        public string? RepoUrl { get; set; }
        public bool Featured { get; set; } = false;
    }
}
