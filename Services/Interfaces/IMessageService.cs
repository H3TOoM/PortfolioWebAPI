using System.Collections.Generic;
using System.Threading.Tasks;
using PortfolioWebAPI.DTOs.Message;

namespace PortfolioWebAPI.Services.Interfaces
{
    public interface IMessageService
    {
        Task<MessageResponseDto> CreateMessageAsync(CreateMessageDto dto);
        Task<IEnumerable<MessageResponseDto>> GetAllMessagesAsync();
        Task<IEnumerable<MessageResponseDto>> GetMessagesByProfileIdAsync(int profileId);
        Task<bool> MarkAsReadAsync(int id);
    }
}
