using System.Collections.Generic;
using System.Threading.Tasks;
using PortfolioWebAPI.DTOs.Skill;

namespace PortfolioWebAPI.Services.Interfaces
{
    public interface ISkillService
    {
        Task<IEnumerable<SkillResponseDto>> GetAllAsync();
        Task<SkillResponseDto?> GetByIdAsync(int id);
        Task<SkillResponseDto> CreateAsync(CreateSkillDto dto);
        Task<SkillResponseDto?> UpdateAsync(int id, UpdateSkillDto dto);
        Task<bool> DeleteAsync(int id);
        Task<IEnumerable<SkillResponseDto>> GetByProfileIdAsync(int profileId);
    }
}
