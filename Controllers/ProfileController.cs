using Microsoft.AspNetCore.Mvc;
using PortfolioWebAPI.DTOs.Profile;
using PortfolioWebAPI.Services.Interfaces;

namespace PortfolioWebAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProfileController : ControllerBase
    {
        private readonly IProfileService _profileService;

        public ProfileController(IProfileService profileService)
        {
            _profileService = profileService;
        }

        [HttpPost]
        public async Task<IActionResult> CreateProfile([FromBody] CreateProfileDto dto)
        {
            var profile = await _profileService.CreateAsync(dto);
            return Ok(ApiResponse<ProfileResponseDto>.SuccessResponse(profile, "Profile created successfully"));
        }

        [HttpGet]
        public async Task<IActionResult> GetProfile()
        {
            // Assuming single profile with id=1 for portfolio
            var profile = await _profileService.GetByIdAsync(2);
            if (profile == null)
                return NotFound(ApiResponse<ProfileResponseDto>.ErrorResponse("Profile not found"));

            return Ok(ApiResponse<ProfileResponseDto>.SuccessResponse(profile));
        }

        [HttpPut]
        public async Task<IActionResult> UpdateProfile([FromBody] UpdateProfileDto dto)
        {
            // Assuming single profile with id=1 for portfolio
            var profile = await _profileService.UpdateAsync(1, dto);
            if (profile == null)
                return NotFound(ApiResponse<ProfileResponseDto>.ErrorResponse("Profile not found"));

            return Ok(ApiResponse<ProfileResponseDto>.SuccessResponse(profile, "Profile updated successfully"));
        }
    }
}