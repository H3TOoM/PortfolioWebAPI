using System.Threading.Tasks;
using PortfolioWebAPI.DTOs.Profile;
using PortfolioWebAPI.Extensions;
using PortfolioWebAPI.Repositories.Interfaces;
using PortfolioWebAPI.Services.Interfaces;

namespace PortfolioWebAPI.Services.Implementations
{
    public class ProfileService : IProfileService
    {
        private readonly IUnitOfWork _unitOfWork;

        public ProfileService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<ProfileResponseDto?> GetByIdAsync(int id)
        {
            var profile = await _unitOfWork.Profiles.GetByIdAsync(id);
            return profile.IfNotNull(MapToDto);
        }

        public async Task<ProfileResponseDto?> UpdateAsync(int id, UpdateProfileDto dto)
        {
            var profile = await _unitOfWork.Profiles.GetByIdAsync(id);

            if (profile == null)
                return null;

            profile.FirstName = !string.IsNullOrWhiteSpace(dto.FirstName) ? dto.FirstName : profile.FirstName;
            profile.LastName = !string.IsNullOrWhiteSpace(dto.LastName) ? dto.LastName : profile.LastName;
            profile.Bio = dto.Bio ?? profile.Bio;
            profile.AvatarUrl = dto.AvatarUrl ?? profile.AvatarUrl;
            profile.ResumeUrl = dto.ResumeUrl ?? profile.ResumeUrl;
            profile.LinkedInUrl = dto.LinkedInUrl ?? profile.LinkedInUrl;
            profile.GitHubUrl = dto.GitHubUrl ?? profile.GitHubUrl;

            await _unitOfWork.Profiles.UpdateAsync(profile);
            await _unitOfWork.SaveChangesAsync();

            return MapToDto(profile);
        }
        private static ProfileResponseDto MapToDto(Entities.Profile profile)
        {
            return new ProfileResponseDto
            {
                Id = profile.Id,
                FirstName = profile.FirstName,
                LastName = profile.LastName,
                Email = profile.Email,
                Bio = profile.Bio,
                AvatarUrl = profile.AvatarUrl,
                ResumeUrl = profile.ResumeUrl,
                LinkedInUrl = profile.LinkedInUrl,
                GitHubUrl = profile.GitHubUrl
            };
        }

        public async Task<ProfileResponseDto> CreateAsync(CreateProfileDto dto)
        {
            var profile = new Entities.Profile
            {
                FirstName = dto.FirstName,
                LastName = dto.LastName,
                Email = dto.Email,
                Bio = dto.Bio,
            };

            await _unitOfWork.Profiles.AddAsync(profile);
            await _unitOfWork.SaveChangesAsync();

            return MapToDto(profile);

        }
    }
}