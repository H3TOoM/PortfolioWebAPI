namespace PortfolioWebAPI.DTOs.Message
{
    public class MessageResponseDto
    {
        public int Id { get; set; }
        public int ProfileId { get; set; }
        public string SenderName { get; set; } = null!;
        public string SenderEmail { get; set; } = null!;
        public string? Subject { get; set; }
        public string? Body { get; set; }
        public DateTime SentAt { get; set; }
        public bool IsRead { get; set; }
    }
}
