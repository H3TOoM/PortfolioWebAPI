namespace PortfolioWebAPI.Configuration
{
    /// <summary>
    /// Email configuration settings from appsettings.json
    /// </summary>
    public class EmailConfiguration
    {
        public string SmtpServer { get; set; } = string.Empty;
        public int Port { get; set; }
        public string SenderEmail { get; set; } = string.Empty;
        public string SenderName { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
        public bool EnableSsl { get; set; } = true;
    }
}