using Microsoft.AspNetCore.Mvc;
using PortfolioWebAPI.DTOs.Project;
using PortfolioWebAPI.Services.Interfaces;

namespace PortfolioWebAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProjectController : ControllerBase
    {
        private readonly IProjectService _projectService;

        public ProjectController(IProjectService projectService)
        {
            _projectService = projectService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll([FromQuery] int pageNumber = 1, [FromQuery] int pageSize = 10)
        {
            var projects = await _projectService.GetAllAsync(pageNumber, pageSize);
            return Ok(ApiResponse<IEnumerable<ProjectResponseDto>>.SuccessResponse(projects));
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var project = await _projectService.GetByIdAsync(id);
            if (project == null)
                return NotFound(ApiResponse<ProjectResponseDto>.ErrorResponse("Project not found"));

            return Ok(ApiResponse<ProjectResponseDto>.SuccessResponse(project));
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateProjectDto dto)
        {
            var project = await _projectService.CreateAsync(dto);
            return CreatedAtAction(nameof(GetById), new { id = project.Id }, ApiResponse<ProjectResponseDto>.SuccessResponse(project, "Project created successfully"));
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] UpdateProjectDto dto)
        {
            var project = await _projectService.UpdateAsync(id, dto);
            if (project == null)
                return NotFound(ApiResponse<ProjectResponseDto>.ErrorResponse("Project not found"));

            return Ok(ApiResponse<ProjectResponseDto>.SuccessResponse(project, "Project updated successfully"));
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var result = await _projectService.DeleteAsync(id);
            if (!result)
                return NotFound(ApiResponse<object>.ErrorResponse("Project not found"));

            return Ok(ApiResponse<object>.SuccessResponse(null, "Project deleted successfully"));
        }

        [HttpGet("featured")]
        public async Task<IActionResult> GetFeatured()
        {
            var projects = await _projectService.GetFeaturedAsync();
            return Ok(ApiResponse<IEnumerable<ProjectResponseDto>>.SuccessResponse(projects));
        }
    }
}