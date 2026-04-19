using Microsoft.AspNetCore.Mvc;
using PortfolioWebAPI.DTOs.Message;
using PortfolioWebAPI.Services.Interfaces;

namespace PortfolioWebAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class MessageController : ControllerBase
    {
        private readonly IMessageService _messageService;

        public MessageController(IMessageService messageService)
        {
            _messageService = messageService;
        }

        [HttpPost]
        public async Task<IActionResult> CreateMessage([FromBody] CreateMessageDto dto)
        {
            var message = await _messageService.CreateMessageAsync(dto);
            return Created("", ApiResponse<MessageResponseDto>.SuccessResponse(message, "Message sent successfully"));
        }

        [HttpGet]
        public async Task<IActionResult> GetAllMessages()
        {
            var messages = await _messageService.GetAllMessagesAsync();
            return Ok(ApiResponse<IEnumerable<MessageResponseDto>>.SuccessResponse(messages));
        }
    }
}