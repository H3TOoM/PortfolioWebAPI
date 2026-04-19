using Microsoft.AspNetCore.Mvc;
using PortfolioWebAPI.DTOs.Skill;
using PortfolioWebAPI.Services.Interfaces;

namespace PortfolioWebAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class SkillController : ControllerBase
    {
        private readonly ISkillService _skillService;

        public SkillController(ISkillService skillService)
        {
            _skillService = skillService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var skills = await _skillService.GetAllAsync();
            return Ok(ApiResponse<IEnumerable<SkillResponseDto>>.SuccessResponse(skills));
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var skill = await _skillService.GetByIdAsync(id);
            if (skill == null)
                return NotFound(ApiResponse<SkillResponseDto>.ErrorResponse("Skill not found"));

            return Ok(ApiResponse<SkillResponseDto>.SuccessResponse(skill));
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateSkillDto dto)
        {
            var skill = await _skillService.CreateAsync(dto);
            return CreatedAtAction(nameof(GetById), new { id = skill.Id }, ApiResponse<SkillResponseDto>.SuccessResponse(skill, "Skill created successfully"));
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] UpdateSkillDto dto)
        {
            var skill = await _skillService.UpdateAsync(id, dto);
            if (skill == null)
                return NotFound(ApiResponse<SkillResponseDto>.ErrorResponse("Skill not found"));

            return Ok(ApiResponse<SkillResponseDto>.SuccessResponse(skill, "Skill updated successfully"));
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var result = await _skillService.DeleteAsync(id);
            if (!result)
                return NotFound(ApiResponse<object>.ErrorResponse("Skill not found"));

            return Ok(ApiResponse<object>.SuccessResponse(null, "Skill deleted successfully"));
        }

        [HttpGet("profile/{profileId}")]
        public async Task<IActionResult> GetByProfileId(int profileId)
        {
            var skills = await _skillService.GetByProfileIdAsync(profileId);
            return Ok(ApiResponse<IEnumerable<SkillResponseDto>>.SuccessResponse(skills));
        }
    }
}