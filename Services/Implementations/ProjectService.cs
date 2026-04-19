using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using PortfolioWebAPI.DTOs.Project;
using PortfolioWebAPI.Entities;
using PortfolioWebAPI.Extensions;
using PortfolioWebAPI.Repositories.Interfaces;
using PortfolioWebAPI.Services.Interfaces;

namespace PortfolioWebAPI.Services.Implementations
{
    public class ProjectService : IProjectService
    {
        private readonly IUnitOfWork _unitOfWork;

        public ProjectService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<IEnumerable<ProjectResponseDto>> GetAllAsync(int pageNumber, int pageSize)
        {
            
            var projects = await _unitOfWork.Projects.GetAllAsync();
            
            var pagedProjects = projects
                .OrderByDescending(p => p.CreatedAt)
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToList();

            return pagedProjects.Select(MapToDto).ToList();
        }

        public async Task<ProjectResponseDto?> GetByIdAsync(int id)
        {
            var project = await _unitOfWork.Projects.GetByIdAsync(id);
            return project.IfNotNull(MapToDto);
        }

        public async Task<ProjectResponseDto> CreateAsync(CreateProjectDto dto)
        {
            var project = new Project
            {
                ProfileId = dto.ProfileId,
                Title = dto.Title,
                Description = dto.Description,
                ImageUrl = dto.ImageUrl,
                LiveDemoUrl = dto.LiveDemoUrl,
                RepoUrl = dto.RepoUrl,
                Featured = dto.Featured,
                CreatedAt = DateTime.UtcNow
            };

            await _unitOfWork.Projects.AddAsync(project);
            await _unitOfWork.SaveChangesAsync();

            return MapToDto(project);
        }

        public async Task<ProjectResponseDto?> UpdateAsync(int id, UpdateProjectDto dto)
        {
            var project = await _unitOfWork.Projects.GetByIdAsync(id);
            
            if (project == null)
                return null;

            project.Title = !string.IsNullOrWhiteSpace(dto.Title) ? dto.Title : project.Title;
            project.Description = dto.Description ?? project.Description;
            project.ImageUrl = dto.ImageUrl ?? project.ImageUrl;
            project.LiveDemoUrl = dto.LiveDemoUrl ?? project.LiveDemoUrl;
            project.RepoUrl = dto.RepoUrl ?? project.RepoUrl;
            project.Featured = dto.Featured ?? project.Featured;

            await _unitOfWork.Projects.UpdateAsync(project);
            await _unitOfWork.SaveChangesAsync();

            return MapToDto(project);
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var project = await _unitOfWork.Projects.GetByIdAsync(id);
            
            if (project == null)
                return false;

            await _unitOfWork.Projects.DeleteAsync(project);
            await _unitOfWork.SaveChangesAsync();

            return true;
        }

        public async Task<IEnumerable<ProjectResponseDto>> GetFeaturedAsync()
        {
            var featuredProjects = await _unitOfWork.Projects.GetFeaturedAsync();
            return featuredProjects.Select(MapToDto).ToList();
        }

        private static ProjectResponseDto MapToDto(Project project)
        {
            return new ProjectResponseDto
            {
                Id = project.Id,
                ProfileId = project.ProfileId,
                Title = project.Title,
                Description = project.Description,
                ImageUrl = project.ImageUrl,
                LiveDemoUrl = project.LiveDemoUrl,
                RepoUrl = project.RepoUrl,
                Featured = project.Featured,
                CreatedAt = project.CreatedAt
            };
        }
    }
}
