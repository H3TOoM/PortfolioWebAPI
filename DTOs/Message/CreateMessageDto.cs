namespace PortfolioWebAPI.DTOs.Message
{
    public class CreateMessageDto
    {
        public int ProfileId { get; set; }
        public string SenderName { get; set; } = null!;
        public string SenderEmail { get; set; } = null!;
        public string? Subject { get; set; }
        public string? Body { get; set; }
    }
}
