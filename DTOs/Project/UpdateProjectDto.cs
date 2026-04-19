namespace PortfolioWebAPI.DTOs.Project
{
    public class UpdateProjectDto
    {
        public string? Title { get; set; }
        public string? Description { get; set; }
        public string? ImageUrl { get; set; }
        public string? LiveDemoUrl { get; set; }
        public string? RepoUrl { get; set; }
        public bool? Featured { get; set; }
    }
}
