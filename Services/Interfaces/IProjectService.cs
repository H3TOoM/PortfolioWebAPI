using System.Collections.Generic;
using System.Threading.Tasks;
using PortfolioWebAPI.DTOs.Project;

namespace PortfolioWebAPI.Services.Interfaces
{
    public interface IProjectService
    {
        Task<IEnumerable<ProjectResponseDto>> GetAllAsync(int pageNumber, int pageSize);
        Task<ProjectResponseDto?> GetByIdAsync(int id);
        Task<ProjectResponseDto> CreateAsync(CreateProjectDto dto);
        Task<ProjectResponseDto?> UpdateAsync(int id, UpdateProjectDto dto);
        Task<bool> DeleteAsync(int id);
        Task<IEnumerable<ProjectResponseDto>> GetFeaturedAsync();
    }
}
