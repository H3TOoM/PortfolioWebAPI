using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using PortfolioWebAPI.DTOs.Skill;
using PortfolioWebAPI.Entities;
using PortfolioWebAPI.Extensions;
using PortfolioWebAPI.Repositories.Interfaces;
using PortfolioWebAPI.Services.Interfaces;

namespace PortfolioWebAPI.Services.Implementations
{
    public class SkillService : ISkillService
    {
        private readonly IUnitOfWork _unitOfWork;

        public SkillService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<IEnumerable<SkillResponseDto>> GetAllAsync()
        {
            var skills = await _unitOfWork.Skills.GetAllAsync();
            return skills.Select(MapToDto).ToList();
        }

        public async Task<SkillResponseDto?> GetByIdAsync(int id)
        {
            var skill = await _unitOfWork.Skills.GetByIdAsync(id);
            return skill.IfNotNull(MapToDto);
        }

        public async Task<SkillResponseDto> CreateAsync(CreateSkillDto dto)
        {
            var skill = new Skill
            {
                ProfileId = dto.ProfileId,
                Name = dto.Name,
                Category = dto.Category,
                Proficiency = ParseProficiency(dto.Proficiency)
            };

            await _unitOfWork.Skills.AddAsync(skill);
            await _unitOfWork.SaveChangesAsync();

            return MapToDto(skill);
        }

        public async Task<SkillResponseDto?> UpdateAsync(int id, UpdateSkillDto dto)
        {
            var skill = await _unitOfWork.Skills.GetByIdAsync(id);
            
            if (skill == null)
                return null;

            skill.Name = !string.IsNullOrWhiteSpace(dto.Name) ? dto.Name : skill.Name;
            skill.Category = dto.Category ?? skill.Category;
            skill.Proficiency = dto.Proficiency != null ? ParseProficiency(dto.Proficiency) : skill.Proficiency;

            await _unitOfWork.Skills.UpdateAsync(skill);
            await _unitOfWork.SaveChangesAsync();

            return MapToDto(skill);
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var skill = await _unitOfWork.Skills.GetByIdAsync(id);
            
            if (skill == null)
                return false;

            await _unitOfWork.Skills.DeleteAsync(skill);
            await _unitOfWork.SaveChangesAsync();

            return true;
        }

        public async Task<IEnumerable<SkillResponseDto>> GetByProfileIdAsync(int profileId)
        {
            var skills = await _unitOfWork.Skills.FindAsync(s => s.ProfileId == profileId);
            return skills.Select(MapToDto).ToList();
        }

        private static ProficiencyLevel? ParseProficiency(string? proficiencyStr)
        {
            if (string.IsNullOrWhiteSpace(proficiencyStr))
                return null;

            if (System.Enum.TryParse<ProficiencyLevel>(proficiencyStr, ignoreCase: true, out var proficiency))
                return proficiency;

            return null;
        }

        private static SkillResponseDto MapToDto(Skill skill)
        {
            return new SkillResponseDto
            {
                Id = skill.Id,
                ProfileId = skill.ProfileId,
                Name = skill.Name,
                Category = skill.Category,
                Proficiency = skill.Proficiency?.ToString()
            };
        }
    }
}
