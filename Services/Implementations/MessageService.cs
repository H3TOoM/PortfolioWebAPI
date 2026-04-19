using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using PortfolioWebAPI.DTOs.Message;
using PortfolioWebAPI.Entities;
using PortfolioWebAPI.Extensions;
using PortfolioWebAPI.Repositories.Interfaces;
using PortfolioWebAPI.Services.Interfaces;

namespace PortfolioWebAPI.Services.Implementations
{
    public class MessageService : IMessageService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IEmailService _emailService;
        private readonly ILogger<MessageService> _logger;

        public MessageService(IUnitOfWork unitOfWork, IEmailService emailService, ILogger<MessageService> logger)
        {
            _unitOfWork = unitOfWork;
            _emailService = emailService;
            _logger = logger;
        }

        public async Task<MessageResponseDto> CreateMessageAsync(CreateMessageDto dto)
        {
            var message = new Message
            {
                ProfileId = dto.ProfileId,
                SenderName = dto.SenderName,
                SenderEmail = dto.SenderEmail,
                Subject = dto.Subject,
                Body = dto.Body,
                SentAt = DateTime.UtcNow,
                IsRead = false
            };

            await _unitOfWork.Messages.AddAsync(message);
            await _unitOfWork.SaveChangesAsync();

            // Get the profile to send email to the owner
            var profile = await _unitOfWork.Profiles.GetByIdAsync(dto.ProfileId);
            
            // Send email to portfolio owner asynchronously (don't block if email fails)
            _ = SendEmailToOwnerAsync(profile?.Email, message);

            return MapToDto(message);
        }

        private async Task SendEmailToOwnerAsync(string? ownerEmail, Message message)
        {
            if (string.IsNullOrWhiteSpace(ownerEmail))
            {
                _logger.LogWarning("Portfolio owner email not found for profile {ProfileId}", message.ProfileId);
                return;
            }

            try
            {
                var emailSubject = $"New Message: {message.Subject}";
                var emailBody = BuildEmailBody(message);
                
                await _emailService.SendEmailAsync(ownerEmail, emailSubject, emailBody);
                _logger.LogInformation("Notification email sent to portfolio owner for message from {SenderName}", message.SenderName);
            }
            catch (Exception ex)
            {
                // Log the error but don't throw - email failure should not break the message creation
                _logger.LogError(ex, "Failed to send notification email to portfolio owner for message from {SenderName}", message.SenderName);
            }
        }

        private static string BuildEmailBody(Message message)
        {
            return $@"
                <html>
                <head>
                    <style>
                        body {{ font-family: Arial, sans-serif; }}
                        .container {{ max-width: 600px; margin: 0 auto; padding: 20px; }}
                        .header {{ background-color: #f0f0f0; padding: 10px; border-radius: 5px; }}
                        .content {{ margin-top: 20px; }}
                        .footer {{ margin-top: 20px; font-size: 12px; color: #666; }}
                    </style>
                </head>
                <body>
                    <div class='container'>
                        <div class='header'>
                            <h2>New Message Received</h2>
                        </div>
                        <div class='content'>
                            <p><strong>From:</strong> {message.SenderName}</p>
                            <p><strong>Email:</strong> {message.SenderEmail}</p>
                            <p><strong>Subject:</strong> {message.Subject}</p>
                            <hr />
                            <p><strong>Message:</strong></p>
                            <p>{message.Body}</p>
                        </div>
                        <div class='footer'>
                            <p>This is an automated email. Please do not reply directly to this address.</p>
                        </div>
                    </div>
                </body>
                </html>";
        }

        public async Task<IEnumerable<MessageResponseDto>> GetAllMessagesAsync()
        {
            var messages = await _unitOfWork.Messages.GetAllAsync();
            return messages
                .OrderByDescending(m => m.SentAt)
                .Select(MapToDto)
                .ToList();
        }

        public async Task<IEnumerable<MessageResponseDto>> GetMessagesByProfileIdAsync(int profileId)
        {
            var messages = await _unitOfWork.Messages.FindAsync(m => m.ProfileId == profileId);
            return messages
                .OrderByDescending(m => m.SentAt)
                .Select(MapToDto)
                .ToList();
        }

        public async Task<bool> MarkAsReadAsync(int id)
        {
            var message = await _unitOfWork.Messages.GetByIdAsync(id);
            
            if (message == null)
                return false;

            message.IsRead = true;
            await _unitOfWork.Messages.UpdateAsync(message);
            await _unitOfWork.SaveChangesAsync();

            return true;
        }

        private static MessageResponseDto MapToDto(Message message)
        {
            return new MessageResponseDto
            {
                Id = message.Id,
                ProfileId = message.ProfileId,
                SenderName = message.SenderName,
                SenderEmail = message.SenderEmail,
                Subject = message.Subject,
                Body = message.Body,
                SentAt = message.SentAt,
                IsRead = message.IsRead
            };
        }
    }
}
