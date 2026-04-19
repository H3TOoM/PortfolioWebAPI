using System.Threading.Tasks;
using PortfolioWebAPI.DTOs.Profile;

namespace PortfolioWebAPI.Services.Interfaces
{
    public interface IProfileService
    {
        Task<ProfileResponseDto> CreateAsync(CreateProfileDto dto);
        Task<ProfileResponseDto?> GetByIdAsync(int id);
        Task<ProfileResponseDto?> UpdateAsync(int id, UpdateProfileDto dto);
    }
}
